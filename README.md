# DataFlow

DataFlow is a microservices-based data ingestion and transformation platform.

## ⚙️ Configuration

See `DataFlow.drawio` for architecture details.

## 🧩 Services

- `DataCollectionService` - Collects the data
- `DataCollectedFilteringService` - Filters the collected data to remove duplicates, will use a hash function to identify duplicates, 
  and will store the data in a MongoDB database.
- `DataRawStorageService` - Stores the deduplicated data in MongoDB (raw)
- `DataTransformationService` - Transforms the data
- `DataStorageService` - Stores the data PostgreSQL (formatted)
- `FrontalService` - Will expose data from the DataStorageService (wich are from Postgres)

- `YarpApiGateway` - API Gateway for routing requests to the appropriate microservices (Yarp to FrontalService)
- 
- `Kafka` - Message bus for inter-service communication
- `Kafka-UI` - User interface for Kafka

- `MongoDb`
- `MongoExpress`

- `PostgreSQL` - Database for data storage
- `PgAdmin` - Database management tool for PostgreSQL

## ⚙️ Configuration

See `appsettings.json` for configurations.

## 🚀 Run The project
For the back end :
- `docker-compose up` and wait for all containers to start,
- on `.\DataFlow\Services\DataStorageService`, run `dotnet ef database update` in order to create or update the database
- on `.\DataFlow`, choose 
  - `DataCollectionService`, 
  - `DataCollectedFilteringService`, 
  - `DataRawStorageService`, 
  - `DataTransformationService`, 
  - `DataStorageService`, 
  - `FrontalService`, 
  - `the YarpApiGateway` api gateway and 
  - `AuthServiceJwt` 
  as startup project

For the front end project :
- navigate to `.\DataFlow\FrontEnd\DataFlowClient`
- run `npm install`
- run `npm start`


```bash
```
