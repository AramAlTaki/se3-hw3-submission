# Book API

Simple layered REST API (Controller → Service → Repository) built with ASP.NET Core.

## Run with Docker
```bash
docker compose up --build
```
The API is available at http://localhost:8080/api/books

## Run locally
```bash
dotnet run
```

## Endpoints
| Method | Path             | Description                               |
|--------|------------------|-------------------------------------------|
| GET    | /api/books       | List all books                            |
| POST   | /api/books       | Add a book (400 if title/author is empty) |
| DELETE | /api/books/{id}  | Delete a book (404 if not found)          |

## Try it (Swagger)
Open http://localhost:8080 (redirects to `/swagger`) and use **Try it out** on each endpoint.

- `POST /api/books` with an empty `title` or `author` returns **400** with the reason.
- `DELETE /api/books/99` (non-existing id) returns **404**.

The raw OpenAPI document is available at `/swagger/v1/swagger.json`.

## Team Members

| الاسم الثلاثي | الرقم الجامعي | GitHub |
| --- | --- | --- |
| بتول وائل مزهر | 1722204671 | @Batoulmezher |
| أحمد محمد السراج | 1714039477 | @ahmad-sj |
| رغد بسام قطيني | 1721122928 | @RaghadKu |
| آرام سعيد التقي | 1721122947 | @AramAlTaki |
| يمان سليمان سفر | 1722168391 | @yamanTDM |

