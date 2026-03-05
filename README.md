# 🧠 MindVault - Personal AI Knowledge Base

MindVault, kişisel notlarınızı vektörel olarak saklayan ve yapay zeka ile bu notlar üzerinde anlamlı aramalar/sohbetler yapmanızı sağlayan bir **RAG (Retrieval-Augmented Generation)** uygulamasıdır.

## 🚀 Teknolojiler ve Mimari

Bu proje, sürdürülebilirlik ve ölçeklenebilirlik için **Clean Architecture** prensipleriyle geliştirilmiştir.

* **Backend:** .NET 9 Web API
* **AI Orchestration:** Microsoft Semantic Kernel
* **Database:** PostgreSQL & Entity Framework Core
* **Vector Search:** Pgvector (Cosine Similarity)
* **Local LLM:** Ollama
    * *Embedding Model:* `nomic-embed-text`
    * *Chat Model:* `qwen2.5`

## ⚙️ Kurulum ve Çalıştırma

Projeyi kendi ortamınızda çalıştırmak için aşağıdaki adımları izleyin:

1. **PostgreSQL ve Pgvector Kurulumu (Docker):**
   ```bash
   docker run -d --name mindvault-db -e POSTGRES_USER=admin -e POSTGRES_PASSWORD=password123 -e POSTGRES_DB=MindVaultDb -p 5433:5432 pgvector/pgvector:pg16