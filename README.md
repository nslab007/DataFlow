# DataFlow

DataFlow is a microservices-based data ingestion and transformation platform.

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

Voir `appsettings.json` pour les URLs et paramètres Kafka.

## 🚀 Lancer avec Docker

```bash
docker-compose up
on DataStorageService => dotnet ef database update

```