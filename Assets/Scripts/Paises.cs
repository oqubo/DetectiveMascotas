using System;
using System.Linq;

namespace DetectiveMascotas
{
    internal static class Paises
    {
        internal static readonly Pais[] Catalogo = DatosEuropa.Filas.Select(fila => new Pais(fila.Split('|'))).ToArray();

        static Paises()
        {
            var indices = Catalogo.Select((pais, indice) => (pais.Codigo, indice))
                .ToDictionary(par => par.Codigo, par => par.indice);
            foreach (var pais in Catalogo)
                pais.Vecinos = pais.CodigosVecinos.Select(codigo => indices[codigo]).ToArray();

            foreach (string enlace in new[] { "ISL DNK", "GBR FRA", "MLT ITA", "CYP GRC" })
            {
                var par = enlace.Split(' ');
                int primero = indices[par[0]];
                int segundo = indices[par[1]];
                Catalogo[primero].Maritimos = Catalogo[primero].Maritimos.Append(segundo).ToArray();
                Catalogo[segundo].Maritimos = Catalogo[segundo].Maritimos.Append(primero).ToArray();
            }
            foreach (var pais in Catalogo)
                pais.Conexiones = pais.Vecinos.Concat(pais.Maritimos).ToArray();
        }

        internal sealed class Pais
        {
            internal readonly string Codigo;
            internal readonly string Nombre;
            internal readonly string[] CodigosVecinos;
            internal readonly string[] Pistas;
            internal int[] Vecinos;
            internal int[] Maritimos = Array.Empty<int>();
            internal int[] Conexiones;

            internal Pais(string[] campos)
            {
                Codigo = campos[0];
                Nombre = campos[1];
                CodigosVecinos = campos[2].Split(' ', StringSplitOptions.RemoveEmptyEntries);
                Pistas = campos.Skip(3).Take(4).Append($"Su capital es {campos[7]}.").ToArray();
            }

            internal bool Permite(int otro, bool maritimo) => (maritimo ? Maritimos : Vecinos).Contains(otro);
        }
    }
}
