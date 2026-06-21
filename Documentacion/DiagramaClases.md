# Diagrama UML de clases

```mermaid
classDiagram
    Estudiante "1" --> "1..5" NotaEstudiante
    Factura "1" --> "1" Cliente
    Factura "1" --> "1..*" ItemPedido
    ItemPedido "*" --> "1" ProductoMenu
    VentaDia "1" --> "5..*" Factura
    EstudianteService ..> Estudiante
    RestauranteService ..> Factura
    ReporteService ..> VentaDia
```

La UI se mantiene separada en `Forms`, los datos en `Models` y la lógica pendiente en `Services`.
