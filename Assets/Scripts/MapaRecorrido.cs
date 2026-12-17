using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace DetectiveMascotas
{
    internal sealed class MapaRecorrido : VisualElement
    {
        private static readonly Color Territorio = new Color32(232, 224, 199, 255);
        private static readonly Color Visitado = new Color32(151, 196, 170, 255);
        private static readonly Color Actual = new Color32(255, 202, 110, 255);
        private static readonly Color Trazo = new Color32(32, 90, 73, 255);

        private readonly IReadOnlyList<int> recorrido;
        private readonly Label nombreActual;

        internal MapaRecorrido(IReadOnlyList<int> recorrido)
        {
            this.recorrido = recorrido;
            AddToClassList("mapa");
            generateVisualContent += Pintar;
            nombreActual = new Label(Paises.Catalogo[recorrido[recorrido.Count - 1]].Nombre);
            nombreActual.AddToClassList("mapa-nombre");
            nombreActual.pickingMode = PickingMode.Ignore;
            Add(nombreActual);
            RegisterCallback<GeometryChangedEvent>(_ => AlinearNombre());
        }

        private Vector2 Proyectar(Vector2 punto)
        {
            const float ancho = 53.95f;
            const float alto = 38;
            float escala = Mathf.Min((contentRect.width - 16) / ancho, (contentRect.height - 16) / alto);
            var margen = (contentRect.size - new Vector2(ancho, alto) * escala) * 0.5f;
            return margen + punto * escala;
        }

        private void AlinearNombre()
        {
            var centro = Proyectar(MapaGeometria.Centros[recorrido[recorrido.Count - 1]]);
            float ancho = Mathf.Min(nombreActual.text.Length * 6.7f + 12, contentRect.width);
            nombreActual.style.width = ancho;
            nombreActual.style.left = Mathf.Clamp(centro.x - ancho * 0.5f, 0, contentRect.width - ancho);
            nombreActual.style.top = Mathf.Clamp(centro.y + 8, 0, contentRect.height - 17);
        }

        private void Pintar(MeshGenerationContext contexto)
        {
            var pincel = contexto.painter2D;
            int ultimo = recorrido[recorrido.Count - 1];
            for (int pais = 0; pais < MapaGeometria.Contornos.Length; pais++)
            {
                Color relleno = Territorio;
                foreach (int paso in recorrido)
                    if (paso == pais) relleno = Visitado;
                if (pais == ultimo) relleno = Actual;
                pincel.fillColor = relleno;
                pincel.strokeColor = new Color32(101, 121, 106, 255);
                pincel.lineWidth = 0.85f;
                if (MapaGeometria.Contornos[pais].Length == 0)
                {
                    pincel.BeginPath();
                    pincel.Arc(Proyectar(MapaGeometria.Centros[pais]), 1.9f, 0, 360);
                    pincel.Fill();
                    pincel.Stroke();
                }
                foreach (var contorno in MapaGeometria.Contornos[pais])
                {
                    pincel.BeginPath();
                    pincel.MoveTo(Proyectar(contorno[0]));
                    for (int i = 1; i < contorno.Length; i++)
                        pincel.LineTo(Proyectar(contorno[i]));
                    pincel.ClosePath();
                    pincel.Fill();
                    pincel.Stroke();
                }
            }

            pincel.strokeColor = Trazo;
            pincel.lineWidth = 2.5f;
            for (int i = 1; i < recorrido.Count; i++)
            {
                var salida = Proyectar(MapaGeometria.Centros[recorrido[i - 1]]);
                var llegada = Proyectar(MapaGeometria.Centros[recorrido[i]]);
                var avance = (llegada - salida).normalized;
                var perpendicular = new Vector2(-avance.y, avance.x);
                var flecha = Vector2.Lerp(salida, llegada, 0.62f);
                pincel.BeginPath();
                if (Paises.Catalogo[recorrido[i - 1]].Permite(recorrido[i], true))
                {
                    for (int tramo = 0; tramo < 8; tramo += 2)
                    {
                        pincel.MoveTo(Vector2.Lerp(salida, llegada, tramo / 8f));
                        pincel.LineTo(Vector2.Lerp(salida, llegada, (tramo + 1) / 8f));
                    }
                }
                else
                {
                    pincel.MoveTo(salida);
                    pincel.LineTo(llegada);
                }
                pincel.MoveTo(flecha - avance * 6 + perpendicular * 4);
                pincel.LineTo(flecha);
                pincel.LineTo(flecha - avance * 6 - perpendicular * 4);
                pincel.Stroke();
            }

            foreach (int pais in recorrido)
            {
                pincel.BeginPath();
                pincel.fillColor = pais == ultimo ? Actual : Trazo;
                pincel.Arc(Proyectar(MapaGeometria.Centros[pais]), 5.2f, 0, 360);
                pincel.Fill();
                pincel.Stroke();
            }
        }
    }
}
