# Sistema Comunitario – Backend

![Status](https://img.shields.io/badge/status-en%20desarrollo-yellow)
![.NET](https://img.shields.io/badge/9-green?logo=.NET)
![C#](https://img.shields.io/badge/CSharp-green?logo=c#)
![License](https://img.shields.io/badge/license-MIT-green)

Este Backend está desarrollado con **APS.NET** y **C#**.

> 🛠 **Estado:** En desarrollo. Actualmente no está desplegado públicamente, pero incluye un Dockerfile listo para producción.

---

## 🚀 Tecnologías utilizadas

- **.NET** 9
- **C#**
- **Nuget Package** como gestor de paquetes
- **Docker** para despliegue

## ⚙️ Instalación y ejecución local

1. **Clonar el repositorio:**

```bash
git clone https://github.com/cyberscript-pro/Comunitario-Backend.git
cd Comunitario-Backend
```

2. **Levantar Base de Datos PostgreSQL:**

> 🛠 **Preparacion:** asumiendo que ya tiene docker instalado y que se encuentra con una terminal o cmd abierto en la carpeta donde se encuentra el docker-compose que es en la raiz del proyecto, ejecute el siguiente comando:

```bash
docker compose up -d
```

3. **Correr las Migraciones en la Base de Datos:**

```bash
dotnet ef migrations add InitialMigration \                                                                                                                                                                                   ─╯
  --project ./Comunitario.Infrastructure/Comunitario.Infrastructure.csproj \
  --startup-project ./Comunitario.RestApi/Comunitario.RestApi.csproj \
  -o ./Comunitario.Infrastructure/Persistence/Migrations

dotnet ef database update \
  --project ./Comunitario.Infrastructure/Comunitario.Infrastructure.csproj \
  --startup-project ./Comunitario.RestApi/Comunitario.RestApi.csproj \
  --connection "Server=localhost;Port=5432;Database=comunitario_dev;User Id=comunitario;Password=admin;"
```

3. **Ejecutar en modo desarrollo:**

```bash
cd Comunitario.RestApi
dotnet restore && dotnet run
```

**📜 Licencia**

Este proyecto se distribuye bajo la licencia _MIT_.