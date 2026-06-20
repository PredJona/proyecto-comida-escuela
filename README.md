# Sistema Académico de Notas y Restaurante

Proyecto Windows Forms para .NET Framework 4.8, compatible con Visual Studio 2022. Integra el Problema 2 (notas de estudiantes) y el Problema 5 (ventas de restaurante) de la Guía de Actividad N.° 4.

## Estado del proyecto

- La aplicación utiliza una sola ventana principal: `FrmPrincipal`.
- Dashboard, Estudiantes, Restaurante, Reportes y Acerca de son `UserControl` cargados dentro de `pnlContenido`.
- `FrmPrincipal` y los cinco `UserControl` usan la estructura real `.cs`, `.Designer.cs` y `.resx`.
- La navegación interna no utiliza `Show`, `ShowDialog` ni formularios secundarios.
- Los modelos están completos.
- Los servicios indicados en el encargo conservan firmas compilables y comentarios `TODO` para trabajo colaborativo.
- Los botones que dependen de lógica pendiente muestran `Funcionalidad pendiente de implementar`.

Consulte `TEST_REPORT.md` para ver las comprobaciones de navegación, layout, funcionalidad mínima y compilación.

Abra `Proy1_Eq__Prob_02_05.sln` en Visual Studio 2022 y restaure los paquetes NuGet si Visual Studio lo solicita.
