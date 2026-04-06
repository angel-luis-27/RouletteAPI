# Roulette API - Prueba Técnica Clean Code

API de ruleta de apuestas online desarrollada en .NET Core 3.1.

## Requisitos 

### Endpoints
- POST /api/Roulette/create - Crear ruleta
- PUT /api/Roulette/open/{id} - Abrir ruleta
- POST /api/Roulette/bet/{rouletteId} - Apostar
- POST /api/Roulette/close/{rouletteId} - Cerrar ruleta
- GET /api/Roulette/list - Listar ruletas

### Reglas de Negocio
-  Apuestas a números (0-36) o colores (Red/Black)
-  Monto máximo: $10,000 USD
-  Header: X-User-Id
-  Número ganador aleatorio
-  Premio número: x5 | Premio color: x1.8
-  Pares = Rojo | Impares = Negro

## Cómo Ejecutar

### Con Docker (Recomendado)
```bash
docker-compose up -d
# Abrir http://localhost:8080

### Sin Docker
# Abrir RouletteAPI.sln en Visual Studio
# Presionar F5
# Abrir https://localhost:44330/swagger
