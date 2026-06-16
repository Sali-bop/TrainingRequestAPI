# Training Request API

API REST desarrollada con ASP.NET Core (.NET 8) para automatizar solicitudes de formación empresarial mediante Power Automate.

## Arquitectura

```
Swagger UI → ASP.NET Core API → Power Automate → Email automático
```

## Tecnologías

- .NET 8
- ASP.NET Core Web API
- Swagger / OpenAPI
- Power Automate (HTTP trigger)

## Endpoints

| Método | Ruta | Descripción |
|--------|------|-------------|
| POST | /api/training | Crear solicitud de formación |
| GET | /api/training/health | Estado de la API |

## Ejecución local

```bash
dotnet restore
dotnet run
```

Swagger disponible en: `http://localhost:5000`

## Configuración de Power Automate

1. Ve a make.powerautomate.com
2. Crea un flujo con trigger "When an HTTP request is received"
3. Copia la URL generada
4. Pégala en `appsettings.json`:

```json
{
  "PowerAutomate": {
    "WebhookUrl": "https://prod-xx.westeurope.logic.azure.com/..."
  }
}
```

## Ejemplo de solicitud

```json
{
  "name": "Ana García",
  "email": "ana@empresa.com",
  "course": "Azure Fundamentals",
  "level": "Básico"
}
```

## Autor

Máster: Desarrollo Full Stack + Arquitecturas Cloud  
Centro: Tajamar Tech  
Año académico: 2025-2026
