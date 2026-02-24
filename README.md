MMORPG Inventory Microservice System

This project explores how an inventory system can be implemented as a standalone backend service rather than being tightly coupled to a single application.

The goal is to understand microservice architecture, service communication, and modular backend design through a practical example inspired by online game systems.

Architecture Overview

The system is composed of multiple backend services:

Catalog Service — manages available items and their definitions

Inventory Service — handles player inventory logic and item ownership

Common Library — shared infrastructure and configuration utilities

Message Broker Integration — services communicate through events

Frontend — simple interface to interact with the system

This setup simulates how real distributed systems separate responsibilities and scale independently.

Tech Stack

.NET backend services

REST APIs

Event-based communication

MongoDB / database persistence

Docker environment

JavaScript frontend

Why This Project Exists

Instead of building a simple inventory module inside one application, I intentionally designed it as a distributed system to better understand:

service boundaries

backend architecture decisions

data consistency challenges

asynchronous communication

real-world backend design patterns

This project is part of my backend learning journey and is continuously evolving.

Project Status

Work in progress.
Currently focused on improving service communication and internal logic.
How to Run
docker-compose up --build
or run services individually via .NET CLI.