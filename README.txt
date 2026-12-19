SIMULADOR DE PRESTAMOS BANCARIOS
1. Extraer todo el ZIP.
2. Abrir SimuladorPrestamos.csproj con Visual Studio Community.
3. Verificar que esté instalado el SDK .NET 8 y la carga ASP.NET y desarrollo web.
4. Presionar Ctrl+F5.
5. Probar: Cliente Juan Perez, monto 1000, tasa mensual 2, cuotas 4.
   Total esperado aproximado: S/ 1050.50 (puede variar un centimo por redondeo).
   El saldo final debe ser cero.

El proyecto usa Razor Pages y C#, CSS local sin dependencias externas.
Se asume tasa mensual, sistema frances y primera cuota un mes despues de hoy.
No requiere base de datos. La ultima cuota se ajusta por redondeo.
