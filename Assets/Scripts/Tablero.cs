using System.Linq;
using UnityEngine;
using UnityEngine.UIElements;

namespace DetectiveMascotas
{
    public sealed class Tablero : MonoBehaviour
    {
        private readonly Persecucion partida = new Persecucion();
        private VisualElement raiz;
        private PanelSettings panel;
        private void Start()
        {
            panel = ScriptableObject.CreateInstance<PanelSettings>();
            panel.themeStyleSheet = Resources.Load<ThemeStyleSheet>("Tema");
            panel.scaleMode = PanelScaleMode.ConstantPixelSize;
            var documento = gameObject.AddComponent<UIDocument>();
            documento.panelSettings = panel;
            raiz = documento.rootVisualElement;
            raiz.AddToClassList("pantalla");
            raiz.styleSheets.Add(Resources.Load<StyleSheet>("Tablero"));
            Dibujar();
        }

        private void OnDestroy()
        {
            if (panel != null) Destroy(panel);
        }

        private void Dibujar()
        {
            var origen = Paises.Catalogo[partida.Origen];
            var destino = Paises.Catalogo[partida.Destino];
            string mascota = partida.NombreMascota;
            var recorrido = partida.RecorridoConfirmado();
            raiz.Clear();
            var scroll = new ScrollView();
            scroll.AddToClassList("desplazamiento");
            scroll.contentContainer.style.alignItems = Align.Center;
            raiz.Add(scroll);
            var pagina = Caja(scroll, "pagina");
            var cabecera = Caja(pagina, "cabecera");
            var marca = Caja(cabecera, "marca");
            Texto(marca, "ACADEMIA DE DETECTIVES", "etiqueta");
            Texto(marca, "Detective de mascotas", "titulo");
            var marcador = Caja(cabecera, "marcador");
            Metrica(marcador, "PUNTOS", partida.Puntos);
            Metrica(marcador, "RACHA", partida.Racha);

            var mesa = Caja(pagina, "mesa");
            var ficha = Caja(mesa, "ficha");
            bool fin = partida.Resuelto && (partida.Capturado || !partida.Acierto);
            Texto(ficha, partida.Capturado ? "MASCOTA RESCATADA" : "MASCOTA DESAPARECIDA", "etiqueta");
            Imagen(ficha, Mascotas.Retratos[partida.Mascota], "retrato");
            Texto(ficha, mascota, "subtitulo");
            Texto(ficha, $"Último avistamiento\n{Paises.Catalogo[recorrido[recorrido.Length - 1]].Nombre}", "origen");

            Texto(ficha, "RASTRO CONFIRMADO", "etiqueta").AddToClassList("etiqueta-mapa");
            ficha.Add(new MapaRecorrido(recorrido));
            Texto(ficha, string.Join(" → ", recorrido.Select(pais => Paises.Catalogo[pais].Nombre)), "recorrido");

            var expediente = Caja(mesa, "expediente");
            if (fin) MostrarDesenlace(expediente, origen, destino, mascota);
            Texto(expediente, $"SALTO {partida.SaltoActual} DE {partida.Saltos}  ·  {partida.Pistas} {(partida.Pistas == 1 ? "PISTA" : "PISTAS")}", "etiqueta");
            Texto(expediente, $"¿Adónde llevaron a {mascota}?", "subtitulo");
            Texto(expediente, partida.CruceMaritimo
                ? $"Cruce marítimo desde {origen.Nombre}. Elige el destino que encaja con las pistas."
                : $"Elige el destino que encaja con las pistas y comparte frontera con {origen.Nombre}.", "texto");
            var pistas = Caja(expediente, "cuaderno");
            for (int i = 0; i < partida.Pistas; i++)
                Texto(pistas, $"{i + 1}. {destino.Pistas[i]}", "pista");

            var respuestas = Caja(expediente, "respuestas");
            foreach (int opcion in partida.Opciones)
            {
                var pais = Paises.Catalogo[opcion];
                var boton = Boton(respuestas, pais.Nombre, () =>
                {
                    partida.Resolver(opcion);
                    Dibujar();
                }, "opcion");
                if (!partida.Resuelto) continue;
                boton.SetEnabled(false);
                if (opcion == partida.Destino) boton.AddToClassList("correcta");
                else if (opcion == partida.Respuesta) boton.AddToClassList("incorrecta");
            }
            if (!partida.Acierto || fin) return;

            var resultado = Caja(expediente, "acierto");
            Texto(resultado, "¡Vas por buen camino!", "resultado");
            Texto(resultado, $"{mascota} pasó por {destino.Nombre}. La persecución continúa.", "texto");
            Boton(expediente, "Seguir el rastro", Siguiente, "continuar").Focus();
        }

        private void MostrarDesenlace(VisualElement expediente, Paises.Pais origen, Paises.Pais destino, string mascota)
        {
            var tarjeta = Caja(expediente, partida.Capturado ? "desenlace-rescate" : "desenlace-fuga");
            tarjeta.AddToClassList("desenlace");
            Texto(tarjeta, partida.Capturado ? "¡Mascota rescatada!" : "¡Mascota perdida!", "desenlace-titulo");

            if (partida.Capturado)
            {
                Texto(tarjeta, $"{mascota} está a salvo en {destino.Nombre}.", "texto");
                Texto(tarjeta, $"+{partida.Premio} puntos  ·  Racha de {partida.Racha}", "desenlace-marcador");
            }
            else
            {
                int respuesta = partida.Respuesta.Value;
                string elegido = Paises.Catalogo[respuesta].Nombre;
                string explicacion = partida.CruceMaritimo
                    ? $"La travesía desde {origen.Nombre} llevaba a {destino.Nombre}."
                    : origen.Permite(respuesta, false)
                        ? $"{elegido} sí limita con {origen.Nombre}. Las pistas señalaban a {destino.Nombre}."
                        : $"{elegido} no limita con {origen.Nombre}. El destino era {destino.Nombre}.";
                Texto(tarjeta, $"{mascota} escapó. Se ha roto la racha.", "desenlace-marcador");
                Texto(tarjeta, explicacion, "texto");
            }
            Boton(tarjeta, "Siguiente caso", Siguiente, "continuar").Focus();
        }

        private void Siguiente()
        {
            partida.Continuar();
            Dibujar();
        }

        private static VisualElement Caja(VisualElement padre, string clase)
        {
            var elemento = new VisualElement();
            elemento.AddToClassList(clase);
            padre.Add(elemento);
            return elemento;
        }

        private static Label Texto(VisualElement padre, string texto, string clase)
        {
            var etiqueta = new Label(texto);
            etiqueta.AddToClassList(clase);
            padre.Add(etiqueta);
            return etiqueta;
        }

        private static void Metrica(VisualElement padre, string nombre, int valor)
        {
            var caja = Caja(padre, "metrica");
            Texto(caja, nombre, "etiqueta");
            Texto(caja, valor.ToString(), "valor");
        }

        private static void Imagen(VisualElement padre, string nombre, string clase)
        {
            var imagen = Caja(padre, clase);
            var retrato = new Image
            {
                image = Resources.Load<Texture2D>($"Arte/{nombre}"),
                scaleMode = ScaleMode.ScaleToFit,
                pickingMode = PickingMode.Ignore
            };
            retrato.style.flexGrow = 1;
            imagen.Add(retrato);
        }

        private static Button Boton(VisualElement padre, string texto, System.Action accion, string clase)
        {
            var boton = new Button(accion) { text = texto };
            boton.AddToClassList(clase);
            padre.Add(boton);
            return boton;
        }
    }
}
