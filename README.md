# Commerce AI Platform

An AI-first commerce platform that demonstrates how AI can manage commerce operations using natural language and tool calling.

## Tech Stack

- .NET 10
- ASP.NET Core Minimal APIs
- Clean Architecture
- PostgreSQL + EF Core
- React + TypeScript
- Vercel
- Railway
- Neon PostgreSQL

## Current Progress

- ✅ Milestone 1 – Product Foundation
- ✅ Milestone 2 – Product Management API
- ✅ Milestone 3 – React UI + AI Chat UI
- ✅ Milestone 4 – Public Cloud Deployment
- ✅ Milestone 5 – AI Tool Calling
- 🚧 Milestone 6 – Agentic Workflows

## Implemented APIs

- Create Product
- Get Products
- Get Product By ID
- Search Products
- Update Product
- Activate Product
- Archive Product
- Delete Product
- AI Chat (`POST /api/chat`)

## AI Tools

The chat assistant calls Application handlers directly through OpenAI function calling:

| Tool | What it does |
| --- | --- |
| `get_products` | List all products |
| `get_product` | Get one product by ID |
| `search_products` | Search by name, SKU, description or category |
| `update_product` | Update price, name, description, SKU, stock, category or image |
| `activate_product` | Set a product to Active |
| `archive_product` | Set a product to Archived |

## Deployment

- Frontend: Vercel
- Backend: Railway
- Database: Neon PostgreSQL

## Goal

Build a production-inspired AI commerce application that showcases:

- AI Tool Calling
- Agentic Workflows
- Natural Language Commerce Operations
- React + .NET
- Cloud Deployment