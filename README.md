# 📚 Book Crawler
> O seu "Zoom" pessoal para livros. Encontre sua próxima leitura pelo menor preço, sempre.

![.NET 10](https://img.shields.io/badge/.NET-10.0-512BD4?style=flat-square&logo=dotnet&logoColor=white)
![Architecture](https://img.shields.io/badge/Architecture-Onion-brightgreen?style=flat-square)
![Status](https://img.shields.io/badge/Status-Em%20Desenvolvimento-orange?style=flat-square)

O **Book Crawler** é uma API robusta construída para rastrear, agregar e comparar preços de livros em diversas lojas virtuais. Cansado de abrir 10 abas no navegador para descobrir onde o livro que você quer está mais barato? Deixa que a nossa aranha faz o trabalho sujo. 🕷️📖

## ✨ Principais Funcionalidades

- 🔍 **Busca Multi-lojas:** Varre simultaneamente os maiores e-commerces.
- 📉 **Histórico de Preços:** Acompanha a variação de valores para você saber se é a hora certa de comprar.
- 🚀 **API Otimizada:** Endpoints rápidos, pensados para alimentar qualquer front-end (Web ou Mobile).
- 🧩 **Extensível:** Quer adicionar uma loja nova? A arquitetura permite plugar novos crawlers facilmente.

---

## 🧅 Por dentro da Arquitetura (Onion)

O projeto foi desenhado sob os princípios da **Onion Architecture** (Arquitetura Cebola), garantindo que as regras de negócio sejam o coração do sistema, totalmente imunes a mudanças de frameworks ou bancos de dados externos.

* 🟣 **`Domain` (O Coração):** Entidades puras (ex: `Book`, `PriceHistory`) e contratos (`IBookScraper`). **Zero dependências externas.**
* 🔵 **`Application` (O Maestro):** Contém os Casos de Uso, DTOs e a orquestração de quem faz o quê.
* 🟢 **`Infrastructure` (O Trabalho Sujo):** Onde a mágica (e a sujeira) acontece. É aqui que vivem o Entity Framework, o HttpClient e os robôs de scraping.
* 🟡 **`API` (A Porta de Entrada):** Endpoints limpos, Minimal APIs e o registro da Injeção de Dependência.

---

## 🛠️ Stack Tecnológica

* **Plataforma:** .NET 10 / C# 14
* **Acesso a Dados:** Entity Framework Core
* **Web Scraping:** HtmlAgilityPack / PuppeteerSharp *(a definir)*
* **Documentação:** Swagger / OpenAPI

---

## 🚀 Como executar localmente

Certifique-se de ter o [.NET 10 SDK](https://dotnet.microsoft.com/) instalado na sua máquina.

1. **Clone o repositório e acesse a pasta:**
   ```bash
   git clone [https://github.com/seu-usuario/book-crawler.git](https://github.com/seu-usuario/book-crawler.git)
   cd book-crawler