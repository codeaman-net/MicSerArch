# MicSerArch

MicSerArch is a lightweight .NET microservices architecture example with an API Gateway using Ocelot and two backend services built with FastEndpoints.

## Architecture

- `MicSerArch.API.Gateway` - API Gateway using Ocelot. It exposes a single entrypoint and forwards requests to the appropriate downstream service.
- `MicSerArch.Author.API` - Author service handling author-related endpoints.
- `MicSerArch.Book.API` - Book service handling book-related endpoints.

## Technology stack

- .NET 10
- FastEndpoints for building minimal APIs in the service projects
- Ocelot for API gateway routing and request forwarding

## Project structure

- `src/MicSerArch.API.Gateway/` - gateway project and `ocelot.json` configuration
- `src/MicSerArch.Author.API/` - author service project
- `src/MicSerArch.Book.API/` - book service project

## Gateway routes

The API gateway exposes the following upstream routes and forwards them to the backend services:

### Author routes

- `GET /api-gateway/v1/author/get/{AuthorId}` -> `http://localhost:5123/api/author/get/{AuthorId}`
- `GET /api-gateway/v1/author/list` -> `http://localhost:5123/api/author/get-all`
- `POST /api-gateway/v1/author/create` -> `http://localhost:5123/api/author/create`
- `DELETE /api-gateway/v1/author/delete/{AuthorId}` -> `http://localhost:5123/api/author/delete/{AuthorId}`

### Book routes

- `GET /api-gateway/v1/book/get/{BookId}` -> `http://localhost:5218/api/book/get/{BookId}`
- `GET /api-gateway/v1/book/list` -> `http://localhost:5218/api/book/get-all`
- `POST /api-gateway/v1/book/create` -> `http://localhost:5218/api/book/create`
- `DELETE /api-gateway/v1/book/delete/{BookId}` -> `http://localhost:5218/api/book/delete/{BookId}`

## Running locally

From the repository root, you can run each project using `dotnet run` from the project folder.

Example workflow:

```bash
# Start the author service
cd src/MicSerArch.Author.API
dotnet run
```

```bash
# Start the book service
cd src/MicSerArch.Book.API
dotnet run
```

```bash
# Start the API gateway
cd src/MicSerArch.API.Gateway
dotnet run
```

### Notes

- The gateway uses `ocelot.json` to define routing and expects the author service on port `5123` and the book service on port `5218`.
- HTTPS redirection is enabled in each project, so the services will attempt to use HTTPS if available.

## Usage examples

The gateway is intended as the primary entrypoint for clients.

### Get author by ID

```bash
curl http://localhost:5187/api-gateway/v1/author/get/1
```

### List authors

```bash
curl http://localhost:5187/api-gateway/v1/author/list
```

### Create author

```bash
curl -X POST http://localhost:5187/api-gateway/v1/author/create \
  -H "Content-Type: application/json" \
  -d '{"name":"Jane Doe"}'
```

### Get book by ID

```bash
curl http://localhost:5187/api-gateway/v1/book/get/1
```

### List books

```bash
curl http://localhost:5187/api-gateway/v1/book/list
```

### Create book

```bash
curl -X POST http://localhost:5187/api-gateway/v1/book/create \
  -H "Content-Type: application/json" \
  -d '{"title":"Example Book","authorId":1}'
```

## Notes

- This README is based on the current solution structure and gateway configuration.
- If you add more services or change ports, update `src/MicSerArch.API.Gateway/ocelot.json` accordingly.
