# ThatsAllToons API

Web API for validating and testing the ThatsAllToons Toon format converter.

## Features

- Convert data to Toon format
- Convert from Toon format back to original data
- Text conversion convenience endpoints
- Health check endpoint
- Swagger/OpenAPI documentation
- CORS enabled for testing

## Running the API

### Prerequisites

- .NET 10 SDK

### Run from command line

```bash
cd src/api/ThatsAllToons.API
dotnet run
```

The API will be available at:
- HTTP: http://localhost:5000
- HTTPS: https://localhost:5001
- Swagger UI: http://localhost:5000/index.html (or root URL)

### Run with specific port

```bash
dotnet run --urls "http://localhost:8080"
```

## API Endpoints

### Health Check

```
GET /api/health
```

Returns API health status.

### Convert Plain JSON to TOON Format

```
POST /api/converter/json-to-toon
Content-Type: application/json

[
  {"id": 1, "name": "Alice", "role": "admin"},
  {"id": 2, "name": "Bob", "role": "user"}
]
```

**Request**: JSON array of objects in the request body  
**Response**: Raw TOON format data (text format, `application/octet-stream`)

Converts JSON array to TOON format:
```
users[2]{id,name,role}:
  1,Alice,admin
  2,Bob,user
```

The format is: `users[count]{field1,field2,...}:\n  value1,value2,...\n  value1,value2,...`

### Convert Plain TOON Format to Plain JSON

```
POST /api/converter/toon-to-json
Content-Type: application/octet-stream

users[2]{id,name,role}:
  1,Alice,admin
  2,Bob,user
```

**Request**: Raw TOON format data in the request body (text format)  
**Response**: Plain JSON array (`application/json`)

Converts TOON format data back to the original JSON array:
```json
[
  {"id": 1, "name": "Alice", "role": "admin"},
  {"id": 2, "name": "Bob", "role": "user"}
]
```

## Testing with cURL

### Convert JSON to TOON format

```bash
curl -X POST "http://localhost:5000/api/converter/json-to-toon" \
  -H "Content-Type: application/json" \
  -d '[
    {"id": 1, "name": "Alice", "role": "admin"},
    {"id": 2, "name": "Bob", "role": "user"}
  ]' \
  --output data.toon
```

This saves the TOON format data to `data.toon` file. The file will contain:
```
users[2]{id,name,role}:
  1,Alice,admin
  2,Bob,user
```

### Convert TOON format back to JSON

```bash
curl -X POST "http://localhost:5000/api/converter/toon-to-json" \
  -H "Content-Type: application/octet-stream" \
  --data-binary "@data.toon"
```

This reads the TOON file and returns the original JSON array.

### Health check

```bash
curl http://localhost:5000/api/health
```

## Testing with Swagger UI

1. Navigate to http://localhost:5000/swagger
2. Use the interactive API documentation to test endpoints
3. Click "Try it out" on any endpoint
4. Enter request data and execute

## Example: Complete Round-Trip Test

```bash
# Step 1: Convert JSON array to TOON format
curl -X POST "http://localhost:5000/api/converter/json-to-toon" \
  -H "Content-Type: application/json" \
  -d '[
    {"id": 1, "name": "Alice", "role": "admin"},
    {"id": 2, "name": "Bob", "role": "user"}
  ]' \
  --output test.toon

# View the TOON format
cat test.toon
# Output: users[2]{id,name,role}:
#           1,Alice,admin
#           2,Bob,user

# Step 2: Convert back from TOON to JSON
curl -X POST "http://localhost:5000/api/converter/toon-to-json" \
  -H "Content-Type: application/octet-stream" \
  --data-binary "@test.toon"
```

The output should be the original JSON array.

## Response Format

### Convert JSON to TOON:
- **Content-Type**: `application/octet-stream`
- **Body**: Raw binary TOON format data
- **File extension**: `.toon` (suggested)

### Convert TOON to JSON:
- **Content-Type**: `application/json`
- **Body**: Plain JSON object (the original JSON that was converted)

### On error:
Returns HTTP error status (400, 500) with error message in the response body.

## Building

```bash
dotnet build -c Release
```

## Publishing

```bash
dotnet publish -c Release -o ./publish
```

