**SYSTEM ANALYSIS AND DESIGN**

1. **Architectural Overview**

ShopOrbit serves as the backend core of a scalable e-commerce platform. From its first version, the system is shaped as a clean and well-organized monolithic application. This structure is not accidental; it is chosen to make the project easy to maintain, simple to understand, and ready to grow when new requirements appear. At this early stage, the focus is on building a solid foundation rather than adding complexity too soon.  
The backend currently supports the essential features of an online store: managing product categories, handling product information, and allowing users to browse, search, and filter items with efficient pagination. These functions demonstrate the system’s basic workflow from API request to database operation. Although the feature set is intentionally small in Submission 1, it reflects the first layer of a much larger architecture that will evolve across the remaining milestones.  
The internal structure of ShopOrbit is divided into four logical layers. Each layer has a clear purpose, reducing confusion and making the codebase easier to work with as it expands. The API layer focuses purely on receiving requests and returning responses. Application logic sits in a separate layer, where service classes handle use cases without being tied to infrastructure concerns. The Domain layer holds the core business rules and entities, remaining independent from any external libraries. The Infrastructure layer deals with database access and EF Core configuration, keeping persistence details away from business logic.  
Designing the system in this way brings several long-term advantages. Because responsibilities are cleanly separated, changes in one area rarely break another. The domain model is free of technology-specific details, which makes future migrations or refactoring less risky. The infrastructure is wrapped behind clear abstractions so that tools like PostgreSQL or EF Core can be replaced or extended without touching the business logic. Meanwhile, the API remains thin and readable, helping the whole system stay consistent and predictable.  
Most importantly, this architecture prepares ShopOrbit for the next stages of development. The clean monolith created in Submission 1 can evolve into a modular monolith in Submission 2, allowing each feature area—such as catalog, orders, or users—to become self-contained. Later, the system can adopt event-driven patterns using RabbitMQ, enabling asynchronous workflows and higher scalability. This gradual evolution path ensures the system grows in complexity only when necessary, without losing stability or clarity.

2. **Quality Attributes**
    1. **Maintainability**

   Maintainability is a central goal in the design of ShopOrbit. The system is structured into the API, Application, Domain, and Infrastructure layers, each serving a clear and distinct purpose. This separation prevents unnecessary coupling and makes it easier to change or extend the system without disrupting unrelated parts. The Domain Layer is kept independent from external frameworks, which helps preserve the core business logic even when infrastructure or tooling changes. Because the responsibilities are well-defined, developers can navigate and update the system with confidence as it expands in future submissions.

    2. **Performance**

   Performance considerations appear early in the project to ensure the system remains responsive as data grows. Read operations use AsNoTracking when appropriate, reducing overhead from EF Core’s change tracker and improving query speed. Pagination is consistently applied to listing endpoints so that the API only returns the data requested by the user rather than loading entire tables. Although caching is not required in Submission 1, the architecture has been prepared so Redis can be introduced smoothly later, helping reduce load on the database during high-traffic scenarios.

    3. **Reliability**

   Reliability is strengthened through consistent control of the database schema using EF Core migrations, ensuring that all development environments share the same structure. Referential integrity is protected through foreign key constraints, which prevent invalid or missing relationships between entities. At the application level, errors are handled systematically in both services and controllers so that failures are reported clearly without destabilizing the system. These small but important measures help the backend remain dependable even as new features are added.

    4. **Extensibility**

   Extensibility is achieved by designing the system around clear abstractions, allowing new features to fit naturally into the existing structure. Services such as IProductService and ICategoryService define clear contracts that other components depend on. This makes it possible to add new modules—such as orders, carts, or inventory—without rewriting existing logic. The layered architecture also allows the project to transition into a modular monolith or evolve into microservices in the future, as required by later submissions.

    5. **Security**

   Security is intentionally lightweight in this initial submission. Since the focus is on the architectural foundation and basic CRUD functionality, advanced security mechanisms are not yet included. Authentication, authorization, and role-based access control will be introduced in Submission 2 using JWT tokens. Even so, the current structure ensures that these security components can be integrated smoothly without disrupting core business logic, thanks to the clean separation between layers.

3. **C4 Model – Context View**

![](/Users/huongnguyen/RiderProjects/ShopOrbit/docs/ContextView.png)

**Hình 1\. Context View – ShopOrbit**

4. **C4 Model \- Container View**

![](/Users/huongnguyen/RiderProjects/ShopOrbit/docs/ContainerView.png)

**Hình 2\. Container View – ShopOrbit**