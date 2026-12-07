# ZivraPlatformAPI

A .NET 8 Web API project.


## Folder Structure
The project is organized into several folders, each serving a specific purpose. Below is a brief overview of the folder structure:

#### Controllers
Contains API controllers that handle HTTP requests and responses. Controllers interact with the services layer to process business logic. And the managers to receive/store data
#### Exceptions
Custom exception classes and middleware for centralized error handling and standardized API error responses.
#### Interfaces
Contains the interfaces used in the applciaiton

#### Manager
Contains classes for handeling database interactions
#### Migrations
Stores Entity Framework Core migration files, which track changes to the database schema over time.
#### Models
Contains the models used in the application

###### DTOs
Data Transfer Objects for moving data between applications.
###### Entity
Entity classes that map to database tables.

###### FHIR
Contains the models used in this application for FHIR (Fast Healthcare Interoperability Resources) data representation.
can be found here: https://github.com/FirelyTeam/firely-net-sdk

#### Repositories
Data access layer that interacts with the database and azure cloud storage

#### Services
Contains business logic
