# Unit Conversion API

## Overview

This project is an ASP.NET Core Web API that provides unit conversion functionality across multiple measurement categories.

Currently supported categories:

* Length (meter, kilometer, foot, inch)
* Weight/Mass (kilogram, gram, pound)
* Temperature (celsius, fahrenheit, kelvin)

The API exposes a REST endpoint that accepts a value, source unit, and target unit, and returns the converted result.

The solution is structured using Clean Architecture principles to keep business logic isolated from the API layer and to make the system easy to maintain and extend.

---

## Technology Stack

* .NET 8
* ASP.NET Core Web API
* Swagger / OpenAPI
* FluentValidation
* xUnit
* Docker
* GitHub Actions

---

## Solution Structure

```text
src/
├── UnitConversion.Api
├── UnitConversion.Application
├── UnitConversion.Domain
└── UnitConversion.Infrastructure

tests/
└── UnitConversion.Tests
```

### Responsibilities

#### UnitConversion.Api

Contains controllers, middleware, dependency injection configuration, and API-specific concerns.

#### UnitConversion.Application

Contains business logic, DTOs, validation, interfaces, and conversion services.

#### UnitConversion.Domain

Contains core domain models and business concepts.

#### UnitConversion.Infrastructure

Contains external integrations and infrastructure concerns. This project is intentionally lightweight in the current implementation but exists to support future extensibility.

#### UnitConversion.Tests

Contains unit tests covering conversion logic and business rules.

---

## Running the Application Locally

### Prerequisites

* .NET 8 SDK
* Git

Verify installation:

```bash
dotnet --version```

---

### Clone Repository

```bash
git clone <repository-url>
cd UnitConversionApi
```

---

### Restore Dependencies

```bash
dotnet restore
```

---

### Build Solution

```bash
dotnet build
```

---

### Run API

```bash
dotnet run --project src/UnitConversion.Api
```

---

### Access Swagger

Open:

```text
https://localhost:5001/swagger
```

or

```text
http://localhost:5000/swagger
```
or 
```text
https://localhost:7228/swagger
```

depending on your local configuration.

---

## Running Tests

```bash
dotnet test
```

---

## Example Request

### POST

```http
POST /api/conversions
```

Request Body:

```json
{
  "value": 100,
  "fromUnit": "meter",
  "toUnit": "foot"
}
```

Response:

```json
{
  "originalValue": 100,
  "fromUnit": "meter",
  "toUnit": "foot",
  "convertedValue": 328.0839895
}
```

---

## Design Decisions

### 1. Strategy Pattern

Different conversion categories have different conversion rules.

A Strategy Pattern was used so that each category (Length, Weight, Temperature) can implement its own conversion logic independently.

Benefits:

* Open for extension
* Easy to add new conversion categories
* Reduced conditional logic
* Better testability

---

### 2. Clean Architecture

Business logic is separated from the API layer.

Benefits:

* Easier maintenance
* Improved testability
* Clear separation of concerns
* Supports future growth of the application

---

### 3. Dependency Injection

All services are registered through ASP.NET Core Dependency Injection.

Benefits:

* Loose coupling
* Easier testing
* Better maintainability

---

### 4. Validation

FluentValidation is used to validate incoming requests before business logic is executed.

Benefits:

* Consistent validation behavior
* Cleaner controllers
* Easier future enhancements

---

### 5. Global Exception Handling

A centralized exception handling middleware was implemented to provide consistent API responses and reduce duplicated error handling code.

---

## Trade-Offs and Future Improvements

### Hardcoded Unit Definitions

For simplicity and to align with the assignment requirements, unit definitions are currently stored in code.

Trade-off:

* Fast implementation
* No external dependencies

Future improvement:

* Store units in a database or configuration store
* Support dynamic addition of units without deployment

---

### Limited Unit Coverage

Only a small set of units is included.

Future improvement:

* Add support for hundreds of units
* Introduce categories such as:

  * Area
  * Volume
  * Speed
  * Pressure
  * Energy

---

### Observability

Logging and telemetry are intentionally kept minimal.

Future improvement:

* Serilog
* OpenTelemetry
* Application Insights

---

### API Versioning

Versioning was omitted to keep the scope focused.

Future improvement:

* Introduce API versioning before public release.

---

## Assumptions

* Unit names are provided in English.
* Unit matching is case-insensitive.
* Unsupported conversions return a validation error.
* Precision requirements are standard floating-point precision.

---
