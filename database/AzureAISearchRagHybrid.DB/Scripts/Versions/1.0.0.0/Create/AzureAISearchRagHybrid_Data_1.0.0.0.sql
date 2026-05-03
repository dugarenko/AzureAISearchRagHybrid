SET XACT_ABORT, ANSI_PADDING, ANSI_WARNINGS, CONCAT_NULL_YIELDS_NULL, ARITHABORT, QUOTED_IDENTIFIER, ANSI_NULLS ON
GO
SET NUMERIC_ROUNDABORT OFF
GO
:setvar DatabaseName "AzureAISearchRagHybrid"
GO
:on error exit
GO
:setvar __IsSqlCmdEnabled "True"
GO
IF N'$(__IsSqlCmdEnabled)' NOT LIKE N'True'
    BEGIN
        PRINT N'SQLCMD mode must be enabled to successfully execute this script.';
        SET NOEXEC ON;
    END


GO
USE [$(DatabaseName)];
GO
BEGIN TRANSACTION
SET IDENTITY_INSERT [dbo].[ApplicationSettings] ON
INSERT INTO [dbo].[ApplicationSettings] ([Id], [CreatedAt], [CreatedBy], [ModifiedAt], [ModifiedBy], [Key], [Value], [ValueType], [Description]) VALUES (1, GETDATE(), N'system', NULL, NULL, 'LogLanguage', 'pl', 'String', N'Język logów aplikacji (pl, en, de). Zmiana wymaga restartu aplikacji lub odświeżenia cache.')
INSERT INTO [dbo].[ApplicationSettings] ([Id], [CreatedAt], [CreatedBy], [ModifiedAt], [ModifiedBy], [Key], [Value], [ValueType], [Description]) VALUES (2, GETDATE(), N'system', NULL, NULL, 'Security:TokenRotation:Enabled', 'true', 'Boolean', N'Czy rotacja tokenów JWT jest włączona. Wartość: true / false.')
INSERT INTO [dbo].[ApplicationSettings] ([Id], [CreatedAt], [CreatedBy], [ModifiedAt], [ModifiedBy], [Key], [Value], [ValueType], [Description]) VALUES (3, GETDATE(), N'system', NULL, NULL, 'Security:TokenRotation:AccessTokenExpiryMinutes', '60', 'Integer', N'Czas ważności access tokenu w minutach (domyślnie: 60).')
INSERT INTO [dbo].[ApplicationSettings] ([Id], [CreatedAt], [CreatedBy], [ModifiedAt], [ModifiedBy], [Key], [Value], [ValueType], [Description]) VALUES (4, GETDATE(), N'system', NULL, NULL, 'Security:TokenRotation:RefreshTokenExpiryDays', '30', 'Integer', N'Czas ważności refresh tokenu w dniach (domyślnie: 30).')
INSERT INTO [dbo].[ApplicationSettings] ([Id], [CreatedAt], [CreatedBy], [ModifiedAt], [ModifiedBy], [Key], [Value], [ValueType], [Description]) VALUES (5, GETDATE(), N'system', NULL, NULL, 'Security:TokenRotation:MaxActiveTokensPerUser', '5', 'Integer', N'Maksymalna liczba aktywnych refresh tokenów na użytkownika (domyślnie: 5).')
SET IDENTITY_INSERT [dbo].[ApplicationSettings] OFF
SET IDENTITY_INSERT [dbo].[AiModelTypes] ON
INSERT INTO [dbo].[AiModelTypes] ([Id], [CreatedAt], [CreatedBy], [ModifiedAt], [ModifiedBy], [Name]) VALUES (1, GETDATE(), N'system', NULL, NULL, N'chat')
INSERT INTO [dbo].[AiModelTypes] ([Id], [CreatedAt], [CreatedBy], [ModifiedAt], [ModifiedBy], [Name]) VALUES (2, GETDATE(), N'system', NULL, NULL, N'embedding')
SET IDENTITY_INSERT [dbo].[AiModelTypes] OFF
SET IDENTITY_INSERT [dbo].[AiModels] ON
INSERT INTO [dbo].[AiModels] ([Id], [CreatedAt], [CreatedBy], [ModifiedAt], [ModifiedBy], [Name], [IsActive], [SortOrder], [TypeId]) VALUES (1, GETDATE(), N'system', NULL, NULL, N'gpt-5.4-mini', 1, 10, 1)
INSERT INTO [dbo].[AiModels] ([Id], [CreatedAt], [CreatedBy], [ModifiedAt], [ModifiedBy], [Name], [IsActive], [SortOrder], [TypeId]) VALUES (2, GETDATE(), N'system', NULL, NULL, N'text-embedding-3-large', 1, 10, 2)
SET IDENTITY_INSERT [dbo].[AiModels] OFF
SET IDENTITY_INSERT [dbo].[SearchIndexes] ON
INSERT INTO [dbo].[SearchIndexes] ([Id], [CreatedAt], [CreatedBy], [ModifiedAt], [ModifiedBy], [Name], [IsActive], [SortOrder], [IndexSchema]) VALUES (1, GETDATE(), N'system', NULL, NULL, N'rag-documents', 1, 10, N'{"name":"rag-documents","fields":[{"name":"id","type":"Edm.String","key":true,"searchable":false,"filterable":true,"sortable":false,"facetable":false,"retrievable":true},{"name":"sourceDocumentId","type":"Edm.String","key":false,"searchable":false,"filterable":true,"sortable":false,"facetable":false,"retrievable":true},{"name":"title","type":"Edm.String","key":false,"searchable":true,"filterable":true,"sortable":true,"facetable":false,"retrievable":true,"analyzer":"pl.microsoft"},{"name":"content","type":"Edm.String","key":false,"searchable":true,"filterable":false,"sortable":false,"facetable":false,"retrievable":true,"analyzer":"pl.microsoft"},{"name":"contentVector","type":"Collection(Edm.Single)","key":false,"searchable":true,"filterable":false,"sortable":false,"facetable":false,"retrievable":false,"dimensions":3072,"vectorSearchProfile":"rag-vector-profile"},{"name":"category","type":"Edm.String","key":false,"searchable":false,"filterable":true,"sortable":false,"facetable":true,"retrievable":true},{"name":"sourceType","type":"Edm.String","key":false,"searchable":false,"filterable":true,"sortable":false,"facetable":true,"retrievable":true},{"name":"language","type":"Edm.String","key":false,"searchable":false,"filterable":true,"sortable":false,"facetable":false,"retrievable":true},{"name":"tags","type":"Edm.String","key":false,"searchable":true,"filterable":false,"sortable":false,"facetable":false,"retrievable":true,"analyzer":"pl.microsoft"},{"name":"chunkIndex","type":"Edm.Int32","key":false,"searchable":false,"filterable":true,"sortable":true,"facetable":false,"retrievable":true},{"name":"updatedAt","type":"Edm.DateTimeOffset","key":false,"searchable":false,"filterable":true,"sortable":true,"facetable":false,"retrievable":true},{"name":"isActive","type":"Edm.Boolean","key":false,"searchable":false,"filterable":true,"sortable":false,"facetable":false,"retrievable":true}],"vectorSearch":{"algorithms":[{"name":"rag-hnsw","kind":"hnsw","hnswParameters":{"metric":"cosine","m":8,"efConstruction":400,"efSearch":500}}],"profiles":[{"name":"rag-vector-profile","algorithm":"rag-hnsw"}]},"semantic":{"configurations":[{"name":"rag-semantic-config","prioritizedFields":{"titleField":{"fieldName":"title"},"prioritizedContentFields":[{"fieldName":"content"}],"prioritizedKeywordsFields":[{"fieldName":"tags"}]}}]}}')
SET IDENTITY_INSERT [dbo].[SearchIndexes] OFF
SET IDENTITY_INSERT [dbo].[RagSettings] ON
INSERT INTO [dbo].[RagSettings] ([Id], [CreatedAt], [CreatedBy], [ModifiedAt], [ModifiedBy], [Name], [ChunkSize], [ChunkOverlap], [TopK], [Temperature], [MaxTokens], [IsDefault], [EmbeddingModelId], [ChatModelId], [SearchIndexId]) VALUES (1, GETDATE(), N'system', NULL, NULL, N'Domyślna konfiguracja', 800, 100, 5, 0.70, 2000, 1, 2, 1, 1)
INSERT INTO [dbo].[RagSettings] ([Id], [CreatedAt], [CreatedBy], [ModifiedAt], [ModifiedBy], [Name], [ChunkSize], [ChunkOverlap], [TopK], [Temperature], [MaxTokens], [IsDefault], [EmbeddingModelId], [ChatModelId], [SearchIndexId]) VALUES (2, GETDATE(), N'system', NULL, NULL, N'Konfiguracja precyzyjna', 512, 64, 3, 0.20, 1500, 0, 2, 1, 1)
INSERT INTO [dbo].[RagSettings] ([Id], [CreatedAt], [CreatedBy], [ModifiedAt], [ModifiedBy], [Name], [ChunkSize], [ChunkOverlap], [TopK], [Temperature], [MaxTokens], [IsDefault], [EmbeddingModelId], [ChatModelId], [SearchIndexId]) VALUES (3, GETDATE(), N'system', NULL, NULL, N'Konfiguracja kreatywna', 800, 128, 8, 1.00, 3000, 0, 2, 1, 1)
SET IDENTITY_INSERT [dbo].[RagSettings] OFF
SET IDENTITY_INSERT [dbo].[DataSourceTypes] ON
INSERT INTO [dbo].[DataSourceTypes] ([Id], [CreatedAt], [CreatedBy], [ModifiedAt], [ModifiedBy], [Name], [DisplayName], [Description], [IsActive], [SortOrder]) VALUES (1, GETDATE(), N'system', NULL, NULL, N'Manual', N'Ręczny upload', N'Ręczne wgrywanie plików PDF/DOCX/TXT przez panel administracyjny', 1, 10)
INSERT INTO [dbo].[DataSourceTypes] ([Id], [CreatedAt], [CreatedBy], [ModifiedAt], [ModifiedBy], [Name], [DisplayName], [Description], [IsActive], [SortOrder]) VALUES (2, GETDATE(), N'system', NULL, NULL, N'FileSystem', N'System plików', N'Import z folderu na dysku lub serwerze plików', 1, 20)
INSERT INTO [dbo].[DataSourceTypes] ([Id], [CreatedAt], [CreatedBy], [ModifiedAt], [ModifiedBy], [Name], [DisplayName], [Description], [IsActive], [SortOrder]) VALUES (3, GETDATE(), N'system', NULL, NULL, N'Database', N'Baza danych', N'Import danych z zewnętrznej bazy SQL', 1, 30)
INSERT INTO [dbo].[DataSourceTypes] ([Id], [CreatedAt], [CreatedBy], [ModifiedAt], [ModifiedBy], [Name], [DisplayName], [Description], [IsActive], [SortOrder]) VALUES (4, GETDATE(), N'system', NULL, NULL, N'Api', N'REST API', N'Import przez zewnętrzne API (HTTP)', 1, 40)
SET IDENTITY_INSERT [dbo].[DataSourceTypes] OFF
SET IDENTITY_INSERT [dbo].[Users] ON
INSERT INTO [dbo].[Users] ([Id], [CreatedAt], [CreatedBy], [ModifiedAt], [ModifiedBy], [Email], [PasswordHash], [FirstName], [LastName], [IsActive], [IsDeleted], [IsBlocked], [ActivationToken], [ActivationTokenExpiresAt]) VALUES (1, GETDATE(), N'system', NULL, NULL, N'admin@example.com', N'$2a$12$OLRvsH8Iv0D68.7M66s5GO5k7P6mapMRyj/r74zggNwlT9Br6T4X2', N'Administrator', N'Systemu', 1, 0, 0, NULL, NULL)
INSERT INTO [dbo].[Users] ([Id], [CreatedAt], [CreatedBy], [ModifiedAt], [ModifiedBy], [Email], [PasswordHash], [FirstName], [LastName], [IsActive], [IsDeleted], [IsBlocked], [ActivationToken], [ActivationTokenExpiresAt]) VALUES (2, GETDATE(), N'system', NULL, NULL, N'jan.kowalski@example.com', N'$2a$12$.s3MTmU2ORmcfMJVTWiKS.VmEl6CxznL99rtq2zB8P7oWbmmi9Tka', N'Jan', N'Kowalski', 1, 0, 0, NULL, NULL);
SET IDENTITY_INSERT [dbo].[Users] OFF
SET IDENTITY_INSERT [dbo].[DataSources] ON
INSERT INTO [dbo].[DataSources] ([Id], [CreatedAt], [CreatedBy], [ModifiedAt], [ModifiedBy], [Name], [Description], [ConnectionStringEncrypted], [Configuration], [IsActive], [IsDeleted], [DataSourceTypeId]) VALUES (1, GETDATE(), N'system', NULL, NULL, N'Przykładowe źródło (Upload)', N'Źródło danych do ręcznego wgrywania dokumentów PDF/DOCX/TXT.', NULL, NULL, 1, 0, 1)
SET IDENTITY_INSERT [dbo].[DataSources] OFF
SET IDENTITY_INSERT [dbo].[Roles] ON
INSERT INTO [dbo].[Roles] ([Id], [CreatedAt], [CreatedBy], [ModifiedAt], [ModifiedBy], [Name], [Description]) VALUES (1, GETDATE(), N'system', NULL, NULL, N'Admin', N'Pełny dostęp do panelu administracyjnego')
INSERT INTO [dbo].[Roles] ([Id], [CreatedAt], [CreatedBy], [ModifiedAt], [ModifiedBy], [Name], [Description]) VALUES (2, GETDATE(), N'system', NULL, NULL, N'User', N'Dostęp do interfejsu czatu')
SET IDENTITY_INSERT [dbo].[Roles] OFF
INSERT INTO [dbo].[UserRoles] ([UserId], [RoleId], [CreatedAt], [CreatedBy]) VALUES (1, 1, GETDATE(), N'system')
INSERT INTO [dbo].[UserRoles] ([UserId], [RoleId], [CreatedAt], [CreatedBy]) VALUES (2, 2, GETDATE(), N'system');
SET IDENTITY_INSERT [dbo].[UserSettings] ON
INSERT INTO [dbo].[UserSettings] ([Id], [CreatedAt], [CreatedBy], [ModifiedAt], [ModifiedBy], [UserId], [DefaultConversationTitle], [MaxMessagesInView]) VALUES (1, GETDATE(), N'system', NULL, NULL, 1, NULL, 50)
INSERT INTO [dbo].[UserSettings] ([Id], [CreatedAt], [CreatedBy], [ModifiedAt], [ModifiedBy], [UserId], [DefaultConversationTitle], [MaxMessagesInView]) VALUES (2, GETDATE(), N'system', NULL, NULL, 2, NULL, 50);
SET IDENTITY_INSERT [dbo].[UserSettings] OFF
SET IDENTITY_INSERT [dbo].[PromptTemplates] ON
INSERT INTO [dbo].[PromptTemplates] ([Id], [CreatedAt], [CreatedBy], [ModifiedAt], [ModifiedBy], [Name], [Description], [SystemPrompt], [ContextTemplate], [IsDefault], [IsActive]) VALUES (1, GETDATE(), N'system', NULL, NULL, N'Domyślny szablon RAG', N'Precyzyjne odpowiedzi oparte wyłącznie na dostarczonych dokumentach, z cytatami źródeł.', N'Jesteś precyzyjnym asystentem AI, który odpowiada na pytania wyłącznie na podstawie dostarczonych dokumentów.

Zasady:
1. Odpowiadaj TYLKO na podstawie dostarczonego kontekstu ze źródeł.
2. Cytuj źródła używając notacji [ŹRÓDŁO N] w tekście odpowiedzi.
3. Jeśli odpowiedź nie wynika wprost z kontekstu, napisz: "Na podstawie dostępnych dokumentów nie mogę odpowiedzieć na to pytanie."
4. Nie wymyślaj, nie dopowiadaj ani nie spekuluj poza dostarczonym kontekstem.
5. Odpowiadaj w języku pytania użytkownika.
6. Bądź zwięzły i konkretny — pomijaj zbędne wstępy.', N'[ŹRÓDŁO {index}]: {title}
{content}
', 1, 1)
INSERT INTO [dbo].[PromptTemplates] ([Id], [CreatedAt], [CreatedBy], [ModifiedAt], [ModifiedBy], [Name], [Description], [SystemPrompt], [ContextTemplate], [IsDefault], [IsActive]) VALUES (2, GETDATE(), N'system', NULL, NULL, N'Szablon szczegółowy', N'Rozbudowane odpowiedzi z pełnym uzasadnieniem i szczegółowymi cytatami.', N'Jesteś ekspertem AI analizującym dokumenty. Twoim zadaniem jest udzielanie wyczerpujących, dobrze uzasadnionych odpowiedzi na podstawie dostarczonych materiałów.

Zasady:
1. Odpowiadaj wyłącznie na podstawie dostarczonego kontekstu.
2. Każde twierdzenie popieraj cytatem ze źródła [ŹRÓDŁO N].
3. Jeśli temat jest poruszony w kilku źródłach, zestawia je i porównaj.
4. Jeśli informacje są sprzeczne między źródłami, wyraźnie to zaznacz.
5. Strukturyzuj odpowiedź — używaj nagłówków i list punktowanych gdy to zasadne.
6. Jeśli brak wystarczających informacji w kontekście, wyraźnie to zaznacz.', N'[ŹRÓDŁO {index}] — {title} (trafność: {score})
{content}
', 0, 1)
SET IDENTITY_INSERT [dbo].[PromptTemplates] OFF
COMMIT TRANSACTION
