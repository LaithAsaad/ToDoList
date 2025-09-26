# ToDoList API

A .NET 6 Web API for managing a To-Do list, containerized with Docker and using SQL Server.

---

## Table of Contents
- [Project Overview](#project-overview)
- [Technologies](#technologies)
- [Prerequisites](#prerequisites)
- [Setup & Run](#setup--run)
- [Docker](#docker)
- [Database](#database)
- [Contributing](#contributing)
- [License](#license)

---

## Project Overview
This project is a multi-layered To-Do List application built with:

- **Domain Layer** – Defines the core entities.
- **Repository Layer** – Handles data access.
- **Service Layer** – Implements business logic.
- **API Layer** – Exposes REST endpoints.

The app uses **SQL Server** for data storage and is fully containerized using Docker for easy deployment.

---

## Technologies
- .NET 6
- C#
- SQL Server 2022
- Docker & Docker Compose

---

## Prerequisites
- [.NET 6 SDK](https://dotnet.microsoft.com/download)
- [Docker](https://www.docker.com/get-started)

---

## Setup & Run

1. Clone the repository:

```bash
git clone https://github.com/LaithAsaad/ToDoList.git
cd ToDoList
