# Proof of Order

Proof of concept foundation for a dockerized microservice based order service.
Includes a REST API for order manipulation, a MongoDB database for persistence and a Kafka broker for event driven communication between services.
The POC include a minimal API with creation and get, saving orders to database and saving accounting informations via a Kafka consumer background worker service.

## Building and statring

At project root :

```sh
docker compose build
```

to build, and :

```sh
docker compose up
```

to up all containers.