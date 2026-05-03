using Azure.Search.Documents.Indexes.Models;
using AzureAISearchRagHybrid.Localization.Resources;
using Microsoft.Extensions.Localization;
using System.Text.Json;

namespace AzureAISearchRagHybrid.Infrastructure.Search;

/// <summary>
/// Statyczna klasa pomocnicza odpowiedzialna za programowe budowanie definicji indeksu
/// Azure AI Search (<see cref="SearchIndex"/>) na podstawie schematu JSON
/// przechowywanego w kolumnie <c>IndexSchema</c> tabeli <c>SearchIndexes</c> w bazie danych.
/// </summary>
/// <remarks>
/// Klasa jest bezstanowa — wszystkie metody są statyczne i nie przechowują żadnego stanu między wywołaniami.
/// Schemat JSON musi zawierać sekcje: <c>name</c>, <c>vectorSearch</c> (z <c>algorithms</c> i <c>profiles</c>)
/// oraz co najmniej jedno pole z właściwością <c>dimensions</c> (pole wektorowe).
/// </remarks>
public static class SearchIndexSchemaBuilder
{
	/// <summary>
	/// Buduje kompletną definicję <see cref="SearchIndex"/> na podstawie schematu JSON.
	/// Nazwa indeksu, wymiary wektora, nazwa algorytmu HNSW i profilu wyszukiwania wektorowego
	/// są odczytywane wyłącznie z dostarczonego JSON-a.
	/// </summary>
	/// <param name="indexSchemaJson">
	/// Schemat indeksu w formacie JSON pobrany z kolumny <c>IndexSchema</c> tabeli <c>SearchIndexes</c>.
	/// Musi zawierać właściwości: <c>name</c>, <c>vectorSearch.algorithms[0].name</c>,
	/// <c>vectorSearch.profiles[0].name</c> oraz pole z właściwością <c>dimensions</c>.
	/// </param>
	/// <returns>
	/// Gotowa definicja <see cref="SearchIndex"/> zawierająca schemat pól dokumentu
	/// oraz konfigurację wyszukiwania wektorowego HNSW.
	/// </returns>
	/// <exception cref="InvalidOperationException">
	/// Zgłaszany, gdy <paramref name="indexSchemaJson"/> jest pusty lub brakuje wymaganej właściwości JSON.
	/// </exception>
	public static SearchIndex Build(string indexSchemaJson, IStringLocalizer<ErrorMessages> errLocalizer)
	{
		if (string.IsNullOrWhiteSpace(indexSchemaJson))
			throw new InvalidOperationException(errLocalizer[nameof(ErrorMessages.IndexSchema_Empty)]);

		using var doc = JsonDocument.Parse(indexSchemaJson);
		var root = doc.RootElement;

		// Odczyt wymaganych wartości konfiguracyjnych z JSON-a
		var indexName = GetRequiredString(root, "name", errLocalizer);
		var (vectorAlgorithmName, vectorProfileName) = ParseVectorConfig(root, errLocalizer);
		var vectorDimensions = ParseVectorDimensions(root, errLocalizer);

		// Konfiguracja wyszukiwania wektorowego: algorytm HNSW powiązany z profilem
		var vectorSearch = new VectorSearch();
		vectorSearch.Algorithms.Add(new HnswAlgorithmConfiguration(vectorAlgorithmName));
		vectorSearch.Profiles.Add(new VectorSearchProfile(vectorProfileName, vectorAlgorithmName));

		// Definicja indeksu z pełnym schematem pól dokumentu
		var index = new SearchIndex(indexName)
		{
			VectorSearch = vectorSearch,
			Fields =
			{
				new SimpleField("id",               SearchFieldDataType.String)        { IsKey = true,  IsFilterable = true },
				new SimpleField("sourceDocumentId", SearchFieldDataType.String)        { IsFilterable = true },
				new SearchableField("title")                                           { IsFilterable = true, IsSortable = true },
				new SearchableField("content"),
				new VectorSearchField("contentVector", vectorDimensions, vectorProfileName),
				new SimpleField("category",   SearchFieldDataType.String)              { IsFilterable = true, IsFacetable = true },
				new SimpleField("sourceType", SearchFieldDataType.String)              { IsFilterable = true, IsFacetable = true },
				new SimpleField("language",   SearchFieldDataType.String)              { IsFilterable = true },
				new SearchableField("tags"),
				new SimpleField("chunkIndex", SearchFieldDataType.Int32)               { IsFilterable = true, IsSortable = true },
				new SimpleField("updatedAt",  SearchFieldDataType.DateTimeOffset)      { IsFilterable = true, IsSortable = true },
				new SimpleField("isActive",   SearchFieldDataType.Boolean)             { IsFilterable = true },
			}
		};

		return index;
	}

	/// <summary>
	/// Parsuje sekcję <c>vectorSearch</c> schematu JSON i zwraca nazwy algorytmu oraz profilu
	/// wyszukiwania wektorowego.
	/// </summary>
	/// <param name="root">Główny element dokumentu JSON ze schematem indeksu.</param>
	/// <returns>
	/// Krotka zawierająca nazwę algorytmu HNSW (<c>AlgorithmName</c>)
	/// i nazwę profilu wyszukiwania (<c>ProfileName</c>).
	/// </returns>
	/// <exception cref="InvalidOperationException">
	/// Zgłaszany, gdy brakuje sekcji <c>vectorSearch</c> lub którejś z wymaganych nazw.
	/// </exception>
	private static (string AlgorithmName, string ProfileName) ParseVectorConfig(JsonElement root, IStringLocalizer<ErrorMessages> errLocalizer)
	{
		if (!root.TryGetProperty("vectorSearch", out var vs))
			throw new InvalidOperationException(errLocalizer[nameof(ErrorMessages.IndexSchema_MissingVectorSearch)]);

		// Odczyt nazwy algorytmu z pierwszego elementu tablicy algorithms
		string? algorithmName = null;
		if (vs.TryGetProperty("algorithms", out var algorithms) && algorithms.GetArrayLength() > 0)
		{
			if (algorithms[0].TryGetProperty("name", out var nameEl))
				algorithmName = nameEl.GetString();
		}

		// Odczyt nazwy profilu z pierwszego elementu tablicy profiles
		string? profileName = null;
		if (vs.TryGetProperty("profiles", out var profiles) && profiles.GetArrayLength() > 0)
		{
			if (profiles[0].TryGetProperty("name", out var nameEl))
				profileName = nameEl.GetString();
		}

		if (string.IsNullOrWhiteSpace(algorithmName))
			throw new InvalidOperationException(errLocalizer[nameof(ErrorMessages.IndexSchema_MissingAlgorithmName)]);

		if (string.IsNullOrWhiteSpace(profileName))
			throw new InvalidOperationException(errLocalizer[nameof(ErrorMessages.IndexSchema_MissingProfileName)]);

		return (algorithmName, profileName);
	}

	/// <summary>
	/// Wyszukuje w tablicy <c>fields</c> schematu JSON pierwsze pole zawierające
	/// właściwość <c>dimensions</c> i zwraca jej wartość jako wymiar wektora embeddingu.
	/// </summary>
	/// <param name="root">Główny element dokumentu JSON ze schematem indeksu.</param>
	/// <returns>Liczba wymiarów wektora embeddingu (np. 1536 dla modelu <c>text-embedding-ada-002</c>).</returns>
	/// <exception cref="InvalidOperationException">
	/// Zgłaszany, gdy żadne pole w schemacie nie zawiera właściwości <c>dimensions</c>.
	/// </exception>
	private static int ParseVectorDimensions(JsonElement root, IStringLocalizer<ErrorMessages> errLocalizer)
	{
		if (root.TryGetProperty("fields", out var fields))
		{
			// Iteracja po polach w poszukiwaniu pola wektorowego z właściwością dimensions
			foreach (var field in fields.EnumerateArray())
			{
				if (field.TryGetProperty("dimensions", out var dim) && dim.ValueKind == JsonValueKind.Number)
					return dim.GetInt32();
			}
		}

		throw new InvalidOperationException(errLocalizer[nameof(ErrorMessages.IndexSchema_MissingDimensions)]);
	}

	/// <summary>
	/// Odczytuje wartość wymaganej właściwości tekstowej z elementu JSON.
	/// Zgłasza wyjątek, jeśli właściwość nie istnieje lub jej wartość jest pusta.
	/// </summary>
	/// <param name="element">Element JSON, w którym poszukiwana jest właściwość.</param>
	/// <param name="propertyName">Nazwa wymaganej właściwości JSON.</param>
	/// <returns>Niepusta wartość tekstowa właściwości.</returns>
	/// <exception cref="InvalidOperationException">
	/// Zgłaszany, gdy właściwość <paramref name="propertyName"/> nie istnieje lub jest pusta.
	/// </exception>
	private static string GetRequiredString(JsonElement element, string propertyName, IStringLocalizer<ErrorMessages> errLocalizer)
	{
		if (element.TryGetProperty(propertyName, out var prop))
		{
			var value = prop.GetString();
			if (!string.IsNullOrWhiteSpace(value))
				return value;
		}

		throw new InvalidOperationException(
			errLocalizer[nameof(ErrorMessages.IndexSchema_MissingRequiredProperty), propertyName]);
	}
}
