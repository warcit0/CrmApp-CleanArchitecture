<div align="center">
  <h1 align="center">CRM Corporativo Multicanal</h1>
  <p align="center">
    Customer Relationship Management enfocado en el seguimiento de prospectos
    <br />
    <a href="#arquitectura"><strong>Explorar Estructura »</strong></a>
  </p>
</div>

<div align="center">

![C#](https://img.shields.io/badge/C%23-239120?style=for-the-badge&logo=c-sharp&logoColor=white)
![Blazor](https://img.shields.io/badge/Blazor-WASM-5C2D91?style=for-the-badge&logo=blazor)
![Clean Architecture](https://img.shields.io/badge/Architecture-Clean-000000?style=for-the-badge)

</div>

## 📖 Resumen del Proyecto

**CrmApp** es un sistema CRM modular construido desde cero en `.NET`, diseñado para centralizar el flujo de prospectos (leads), estructurar embudos de ventas, administrar carteras de clientes y agendar interacciones en un panel de control unificado y fluido.

### 💼 Casos de Uso del Dominio
- **Gestión de Leads:** Captación, seguimiento (follow-ups) y calificación comercial.
- **Pipeline de Ventas:** Kanban interactivo para visualizar conversiones.
- **Agenda y Tareas:** Sincronización de eventos a nivel aplicación.

---

## 🏗️ Enfoque Técnico (Clean Architecture)

```text
📦 CrmApp
 ┣ ⚙️ CrmApp.API          (Capa de exposición)
 ┣ 🧠 CrmApp.Application  (Lógica DTOs y Servicios de Casos de uso)
 ┣ 🏛️ CrmApp.Domain       (Restricciones C#, Enum, Entidades Lead/Contact)
 ┣ 💾 CrmApp.Infrastructure (EF Core, SqlServer)
 ┗ 💻 CrmApp.Frontend     (UI Dinámica en Blazor)
```

Las ventajas técnicas logradas en esta arquitectura incluyen:
* **Fácil Testing:** Posibilidad de escribir unit tests sobre `Application` y `Domain` simulando los repositorios sin levantar la DB.
* **DRY & SOLID principles:** Cumplimiento total, cada módulo tiene una única razón para cambiar.
* **Separación de Estados:** El Frontend gestiona su estado de forma autónoma.

---

## 🚀 Despliegue Local

1. Actualiza el Schema en tu servidor SQL:
   ```bash
   cd CrmApp.Infrastructure
   dotnet ef database update -s ../CrmApp.API
   ```
2. Despliega la API y el Servicio REST:
   ```bash
   cd ../CrmApp.API
   dotnet run
   ```
3. Lanza el Panel UI CrmApp:
   ```bash
   cd ../CrmApp.Frontend
   dotnet run
   ```
