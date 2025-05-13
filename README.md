# DataFlow

DataFlow is a microservices-based data ingestion and transformation platform.

## ⚙️ Configuration

See `DataFlow.drawio` for architecture details.

## 🧩 Services

- `DataCollectionService` - Collects the data
- `DataTransformationService` - Transforms the data
- `DataStorageService` - Stores the data in MongoDB/PostgreSQL
- `Kafka` - Message bus for inter-service communication
- `Kafka-UI` - User interface for Kafka
- `MongoDb`
- `MongoExpress`
- `PostgreSQL` - Database for data storage
- `PgAdmin` - Database management tool for PostgreSQL

## ⚙️ Configuration

See `appsettings.json` for configurations.

## 🚀 Run The project

```bash
docker-compose up
on DataStorageService => dotnet ef database update

```
