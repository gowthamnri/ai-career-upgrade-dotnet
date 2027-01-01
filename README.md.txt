# AI Payment Investigation Assistant

An AI-ready enterprise payment analysis API
developed using .NET 10 and C#.

## Features

- Payment transaction analysis
- Payment status and currency validation
- Rule-based risk classification
- Replaceable AI service architecture
- Structured logging
- Asynchronous programming
- Dependency injection
- xUnit automated testing

## Technologies

- .NET 10
- ASP.NET Core Minimal APIs
- C# 14
- xUnit
- Git

## Run the application

dotnet run --project PaymentAI.Api --urls http://localhost:5000

## Run automated tests

dotnet test PaymentAI.sln

## Current implementation

Day 1 uses a deterministic mock AI provider.

Future enhancements include real LLM integration,
database persistence, RAG, AI agents and cloud deployment.

## Disclaimer

This project uses synthetic payment data and
illustrative risk classification rules.
It is intended for learning and demonstration.
