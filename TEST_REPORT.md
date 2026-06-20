# Reporte de pruebas

Fecha de verificación: 19 de junio de 2026.

## Correcciones realizadas

- Se sustituyó `FrmInicio` por una única ventana principal llamada `FrmPrincipal`.
- Se creó el panel central `pnlContenido` y el método centralizado `CargarVista(UserControl vista)`.
- Los botones del sidebar reemplazan el contenido del panel central sin abrir ventanas nuevas.
- Se eliminó `FormNavigator` y toda navegación basada en `ShowDialog`.
- Se ajustaron anclajes, docking y dimensiones para las áreas centrales correspondientes a 1366x768 y 1600x900.
- Se conservaron el tema oscuro, las tarjetas, los iconos FontAwesome y los `DataGridView` estilizados.

## Formularios convertidos

| Formulario anterior | Vista actual |
|---|---|
| `FrmInicio` | `FrmPrincipal` + `UcDashboard` |
| `FrmEstudiantes` | `UcEstudiantes` |
| `FrmRestaurante` | `UcRestaurante` |
| `FrmReportes` | `UcReportes` |
| `FrmAcercaDe` | `UcAcercaDe` |

Cada formulario o vista conserva archivos `.cs`, `.Designer.cs` y `.resx`, con `InitializeComponent()` dentro del archivo Designer.

## Pruebas de navegación

Se invocaron los manejadores reales del sidebar mediante reflexión y se comprobó el tipo cargado en `pnlContenido`:

- Inicio -> `UcDashboard`: correcto.
- Estudiantes -> `UcEstudiantes`: correcto.
- Restaurante -> `UcRestaurante`: correcto.
- Reportes -> `UcReportes`: correcto.
- Acerca de -> `UcAcercaDe`: correcto.
- La asamblea contiene exactamente un tipo derivado de `Form`: `FrmPrincipal`.
- No se crean formularios de nivel superior durante la navegación.

La búsqueda global confirmó que no existen `ShowDialog`, `new FrmEstudiantes`, `new FrmRestaurante`, `new FrmReportes` ni `new FrmAcercaDe`. `Application.Run` aparece una sola vez y apunta a `FrmPrincipal`. Las apariciones de `MessageBox.Show` corresponden únicamente a mensajes de validación o confirmación, no a navegación.

## Pruebas funcionales mínimas

- Agregar estudiante válido: se insertó una fila correctamente.
- Limpiar estudiantes: la tabla regresó a cero filas.
- Agregar producto al pedido: se insertó una fila correctamente.
- Quitar producto del pedido: la tabla regresó a cero filas.
- Nuevo cliente: reinició los datos del pedido sin excepción.
- No existe ningún `NotImplementedException` en el proyecto.
- Las operaciones todavía pendientes muestran `Funcionalidad pendiente de implementar`.

## Verificación visual automatizada

Se instanciaron los cinco `UserControl`, se ejecutó su layout y se recorrieron recursivamente los límites de sus controles:

- Área central de 1146x675, equivalente a 1366x768: 0 controles recortados.
- Área central de 1380x807, equivalente a 1600x900: 0 controles recortados.
- Se verificaron las dos pestañas de `UcReportes`.

## Compilación

- Configuración: Debug / Any CPU.
- Plataforma objetivo: .NET Framework 4.8.
- Resultado: compilación correcta, 0 errores.
- Ejecutable: `bin/Debug/net48/Proy1_Eq__Prob_02_05.exe`.

## Archivos modificados o creados

- `Program.cs`
- `Proy1_Eq__Prob_02_05.csproj`
- `Utils/TemaApp.cs`
- `Forms/FrmPrincipal.cs`
- `Forms/FrmPrincipal.Designer.cs`
- `Forms/FrmPrincipal.resx`
- `Views/UcDashboard.cs`, `.Designer.cs`, `.resx`
- `Views/UcEstudiantes.cs`, `.Designer.cs`, `.resx`
- `Views/UcRestaurante.cs`, `.Designer.cs`, `.resx`
- `Views/UcReportes.cs`, `.Designer.cs`, `.resx`
- `Views/UcAcercaDe.cs`, `.Designer.cs`, `.resx`
- `README.md`
- `TEST_REPORT.md`

Se eliminaron los formularios secundarios anteriores y `Utils/FormNavigator.cs`.

## Pendientes con TODO

- `EstudianteService`: cálculos de promedio, promedio general, desviación, máximo, mínimo y validación de notas.
- `RestauranteService`: subtotal, promoción, descuento, total, cambio y condición de pensionado/jubilado.
- `ReporteService`: resúmenes, ventas por día y total general.
- `ExportacionService`: exportación de estudiantes, restaurante y reporte general.
- `DatosPruebaService`: estudiantes, menú y ventas de prueba.
- `ValidacionService`: conserva validaciones mínimas y puede ampliarse por el equipo.
