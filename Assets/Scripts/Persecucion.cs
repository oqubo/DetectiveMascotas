using System;
using System.Linq;

namespace DetectiveMascotas
{
    public sealed class Persecucion
    {
        private readonly Random azar;
        private int[] ruta;
        private bool[,] tramos;
        private int posicion;
        private readonly int[] turnoMascotas = new int[Mascotas.Nombres.Length];
        private int turnoMascota = Mascotas.Nombres.Length;

        public int Mascota { get; private set; }
        public string NombreMascota => Mascotas.Nombres[Mascota];

        public Persecucion() : this(new Random()) { }

        public Persecucion(Random azar)
        {
            this.azar = azar;
            NuevoCaso();
        }

        public int Puntos { get; private set; }
        public int Racha { get; private set; }
        public int Premio { get; private set; }
        public int Saltos { get; private set; } = 1;
        public int Pistas { get; private set; } = 3;
        public int SaltoActual => posicion + 1;
        public int Origen => ruta[posicion];
        public int Destino => ruta[posicion + 1];
        public bool CruceMaritimo => Paises.Catalogo[Origen].Permite(Destino, true);
        public int[] Opciones { get; private set; }
        public int? Respuesta { get; private set; }
        public bool Resuelto => Respuesta.HasValue;
        public bool Acierto => Respuesta == Destino;
        public bool Capturado => Acierto && SaltoActual == Saltos;

        internal int[] RecorridoConfirmado() => ruta.Take(posicion + (Acierto ? 2 : 1)).ToArray();

        public void Resolver(int respuesta)
        {
            if (Resuelto || !Opciones.Contains(respuesta)) return;
            Respuesta = respuesta;
            if (Capturado)
            {
                Racha++;
                Premio = 100 + 50 * Math.Min(Racha - 1, 4);
                Puntos += Premio;
            }
            else if (!Acierto)
            {
                Racha = 0;
            }
        }

        public void Continuar()
        {
            if (!Resuelto) return;
            if (Acierto && !Capturado)
            {
                posicion++;
                PrepararSalto();
                return;
            }

            int ajuste = Capturado ? 1 : -1;
            Saltos = Math.Clamp(Saltos + ajuste, 1, 5);
            Pistas = Math.Clamp(Pistas - ajuste, 1, 5);
            NuevoCaso();
        }

        private void NuevoCaso()
        {
            ElegirMascota();
            int anterior = ruta == null ? -1 : ruta[0];
            int cantidadPaises = Paises.Catalogo.Length;
            int inicio = Elegir(Enumerable.Range(0, cantidadPaises).Where(pais => pais != anterior).ToArray());
            ruta = new int[Saltos + 1];
            tramos = new bool[cantidadPaises, cantidadPaises];
            ruta[0] = inicio;
            for (int i = 1; i < ruta.Length; i++)
            {
                int origen = ruta[i - 1];
                var vecinos = Paises.Catalogo[origen].Conexiones;
                var nuevos = vecinos.Where(pais => !tramos[origen, pais]).ToArray();
                var candidatos = nuevos.Length > 0 ? nuevos : vecinos;
                if (i > 1 && candidatos.Length > 1)
                    candidatos = candidatos.Where(pais => pais != ruta[i - 2]).ToArray();
                int destino = Elegir(candidatos);
                tramos[origen, destino] = tramos[destino, origen] = true;
                ruta[i] = destino;
            }
            posicion = 0;
            Premio = 0;
            PrepararSalto();
        }

        private void PrepararSalto()
        {
            Respuesta = null;
            var origen = Paises.Catalogo[Origen];
            bool maritimo = CruceMaritimo;
            var vecinos = (maritimo ? origen.Maritimos : origen.Vecinos).Where(pais => pais != Destino).ToArray();
            var distractores = Enumerable.Range(0, Paises.Catalogo.Length)
                .Where(pais => pais != Origen && !origen.Permite(pais, maritimo)).ToArray();
            int distractor = Elegir(distractores);
            int alternativa = vecinos.Length > 0 ? Elegir(vecinos)
                : Elegir(distractores.Where(pais => pais != distractor).ToArray());
            Opciones = new[] { Destino, alternativa, distractor };
            for (int i = Opciones.Length - 1; i > 0; i--)
            {
                int otro = azar.Next(i + 1);
                (Opciones[i], Opciones[otro]) = (Opciones[otro], Opciones[i]);
            }
        }

        private void ElegirMascota()
        {
            if (turnoMascota == turnoMascotas.Length)
            {
                for (int i = 0; i < turnoMascotas.Length; i++)
                    turnoMascotas[i] = i;
                for (int i = turnoMascotas.Length - 1; i > 0; i--)
                {
                    int otro = azar.Next(i + 1);
                    (turnoMascotas[i], turnoMascotas[otro]) = (turnoMascotas[otro], turnoMascotas[i]);
                }
                if (ruta != null && turnoMascotas[0] == Mascota)
                {
                    int alternativa = azar.Next(1, turnoMascotas.Length);
                    (turnoMascotas[0], turnoMascotas[alternativa]) = (turnoMascotas[alternativa], turnoMascotas[0]);
                }
                turnoMascota = 0;
            }
            Mascota = turnoMascotas[turnoMascota++];
        }

        private int Elegir(int[] valores) => valores[azar.Next(valores.Length)];
    }
}
