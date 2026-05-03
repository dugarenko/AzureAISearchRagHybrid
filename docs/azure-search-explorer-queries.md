# Azure AI Search — przykładowe zapytania do Eksploratora wyszukiwania

Zapytania w formacie JSON dla **Search Explorer** w Azure Portal.  
Zakładka: **Search explorer → JSON view**, indeks: `rag-documents`.

---

## 1. Pełnotekstowe — wyszukaj wszystko o deploymencie

```json
{
  "search": "procedura wdrożenia na produkcję",
  "queryType": "full",
  "searchFields": "title,content,tags",
  "select": "id,sourceDocumentId,title,category,sourceType,tags,chunkIndex",
  "highlight": "content",
  "highlightPreTag": "**",
  "highlightPostTag": "**",
  "top": 5
}
```

---

## 2. Semantyczne — pytanie naturalne (wymaga semantic config)

```json
{
  "search": "co zrobić gdy aplikacja nie startuje po wdrożeniu",
  "queryType": "semantic",
  "semanticConfiguration": "rag-semantic-config",
  "select": "id,title,category,sourceType,chunkIndex",
  "captions": "extractive",
  "answers": "extractive|count-3",
  "top": 5
}
```

---

## 3. Filtr po kategorii + wyszukiwanie

```json
{
  "search": "hasła bezpieczeństwo dostępy",
  "queryType": "full",
  "filter": "category eq 'security' and isActive eq true",
  "select": "id,title,category,sourceType,tags,chunkIndex",
  "orderby": "title asc",
  "top": 10
}
```

---

## 4. Facety — policz dokumenty per kategoria i typ źródła

> `top: 0` — interesują nas tylko facety, nie wyniki

```json
{
  "search": "*",
  "filter": "isActive eq true",
  "facets": [
    "category,count:10",
    "sourceType,count:10"
  ],
  "select": "id,title,category,sourceType",
  "top": 0
}
```

---

## 5. Przeglądaj wszystkie chunki jednego dokumentu

```json
{
  "search": "*",
  "filter": "sourceDocumentId eq 'DOC-003' and isActive eq true",
  "select": "id,sourceDocumentId,title,chunkIndex,updatedAt",
  "orderby": "chunkIndex asc",
  "top": 20
}
```

---

## 6. Filtr po sourceType + fraza dokładna

```json
{
  "search": "\"CI/CD\" OR \"pipeline\"",
  "queryType": "full",
  "filter": "sourceType eq 'wiki'",
  "select": "id,title,category,sourceType,tags,chunkIndex",
  "top": 5
}
```

---

## 7. Fuzzy search — obsługuje literówki

> `~1` oznacza odległość edycji 1 — znajdzie np. "mikroservis" zamiast "mikroserwis"

```json
{
  "search": "mikroserwisy~1 architektura~1",
  "queryType": "full",
  "select": "id,title,category,tags,chunkIndex",
  "top": 5
}
```

---

## 8. Sortuj po dacie — najnowsze dokumenty

```json
{
  "search": "*",
  "filter": "isActive eq true",
  "select": "id,title,category,sourceType,updatedAt",
  "orderby": "updatedAt desc",
  "top": 10
}
```

---

## 9. Boosting — tytuł ważniejszy niż treść

> `^3` — wyniki gdzie słowo trafiło w tytuł mają 3× wyższy score

```json
{
  "search": "standardy konwencje",
  "queryType": "full",
  "searchFields": "title^3,tags^2,content",
  "select": "id,title,category,tags,chunkIndex",
  "top": 5
}
```

---

## 10. Tylko ADR-y i policy — filtr wielowartościowy

```json
{
  "search": "*",
  "filter": "sourceType eq 'adr' or sourceType eq 'policy'",
  "select": "id,title,category,sourceType,tags",
  "orderby": "title asc",
  "top": 10
}
```

---

## 11. Sprawdź czy indeks widzi dokumenty (diagnoza)

```json
{
  "search": "*",
  "select": "id,sourceDocumentId,title,category,sourceType,chunkIndex,isActive",
  "orderby": "sourceDocumentId asc, chunkIndex asc",
  "top": 50
}
```
