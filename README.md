# DataFlow

DataFlow is a microservices-based data ingestion and transformation platform.

## ⚙️ Configuration

See `DataFlow.drawio` for architecture details.

## 🧩 Services
- `AuthServiceJwt` - Authentication service using JWT tokens
- `YarpApiGateway` - API Gateway for routing requests to the appropriate microservices (Yarp to FrontalService)

- `DataCollectionService` - Collects the data
- `DataCollectedFilteringService` - Filters the collected data to remove duplicates, will use a hash function to identify duplicates, 
  and will store the data in a MongoDB database.
- `DataRawStorageService` - Stores the deduplicated data in MongoDB (raw)
- `DataTransformationService` - Transforms the data
- `DataStorageService` - Stores the data PostgreSQL (formatted)
- `FrontalService` - Will expose data from the DataStorageService (wich are from Postgres)

- `Kafka` - Message bus for inter-service communication
- `Kafka-UI` - User interface for Kafka

- `MongoDb` - Database for raw data storage, data deduplication, statistics
- `MongoExpress` - User interface for MongoDB

- `PostgreSQL` - Database for data storage
- `PgAdmin` - Database management tool for PostgreSQL

- `ELK Stack` - Elasticsearch, FluentBit (Logstash lighter alternative), Kibana for logging and monitoring
	- `FluentBit` - Lightweight log processor and forwarder (instead of Logstash wich is more resource-intensive)
	- `Elasticsearch` - Search and analytics engine
	- `Kibana` - Visualization tool for Elasticsearch
## ⚙️ Configuration

See `appsettings.json` for configurations.

## 🚀 Run The project
- `docker-compose -f docker-compose-kafka.yml -f docker-compose-dataflow.yml -f docker-compose-elk.yml up` and wait for all containers to start,
	- or `docker-compose -f docker-compose-kafka.yml -f docker-compose-dataflow.yml up` if you don't want to run the ELK stack (Elasticsearch, FluentBit(Logstash lighter alternative), Kibana)
	- or `docker-compose -f docker-compose-kafka.yml -f up` if you don't want to run the ELK stack and the DataFlow services
  	- or `docker-compose -f docker-compose-elk.yml up` if you don't want to run the Kafka stack and the DataFlow services
  	- or `docker-compose -f docker-compose-dataflow.yml up` if you don't want to run the Kafka stack and the ELK stack, but services won't be able to communicate with each other

For the observability (ELK stack) :
- (1) before running `FluentBit`, you have to create the configuration file `fluentbit\fluent-bit.conf`, you can do it by opening CMD at the root of the project `mkdir fluentbit && type nul > fluentbit\fluent-bit.conf`, 

- (2) since the logs are passing by Kafka, you need to create a topic dedicated for `logs`
	- Open kafka in bash mode: ```docker exec -it dataflow-kafka-broker-1-1 bash```
		- You can wait for the Producer to create the topic automatically, but it is recommanded to create it manually
	- Create a topic for logs (named `logs-dataflow`) by running the following command in the Kafka container bash:
		```
		kafka-topics --bootstrap-server kafka-broker-1:29092 --create --topic logs-dataflow --partitions 1 --replication-factor 1
		```

	- Check if the topic is created by running in the same bash:
		```
		kafka-topics --bootstrap-server kafka-broker-1:29092 --list
		```
	- Exit the Kafka container bash by running `exit`
 - (3) Since ELK is consumming a lot of resources, you may change the WSL2 memory limitations by updating the `wslconfig` file at `%USERPROFILE%\.wslconfig` (you can create it if it doesn't exist) with the following content:
	```
	[wsl2]
	memory=8GB   # max allowed memory for WSL2
	processors=4 # max allowed processors for WSL2
	swap=2GB     # max allowed swap memory for WSL2
	```
	- But make sure your computer has enough resources to run the ELK stack, otherwise you may face performance issues.


For the back end :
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


## ⚡ Investigations
- `ElasticSearch` is using a lot of resources, FYI my computer has 32GB of RAM. A lighter version of Elasticsearch is `OpenSearch`, but `OpenSearch Dashboard` should be used instead of Kibana.
	- You can update the memory limitations of `docker` by updating the `daemon.json` at `%USERPROFILE%\.docker`
- If for some reasons you have issues with the Kafka broker, you can check the logs of the Kafka broker container by running:
```
docker logs dataflow-kafka-broker-1-1
```
- If you need to see the resource consumption statistics, just run 
```
docker stats
```


