using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;

public static class PrepararPrototipo
{
    private const string Escena = "Assets/Detective.unity";

    [MenuItem("Detective/Compilar WebGL")]
    public static void CompilarWeb() => Compilar(BuildOptions.None);

    [MenuItem("Detective/Compilar y probar WebGL")]
    public static void ProbarWeb() => Compilar(BuildOptions.AutoRunPlayer);

    private static void Compilar(BuildOptions opciones)
    {
        PlayerSettings.productName = "Detective de mascotas";
        PlayerSettings.WebGL.compressionFormat = WebGLCompressionFormat.Disabled;
        PlayerSettings.WebGL.template = "PROJECT:Detective";
        var resultado = BuildPipeline.BuildPlayer(new BuildPlayerOptions
        {
            scenes = new[] { Escena },
            locationPathName = "Builds/WebGL",
            target = BuildTarget.WebGL,
            options = opciones
        });
        if (resultado.summary.result != BuildResult.Succeeded)
            throw new BuildFailedException($"Compilación WebGL: {resultado.summary.result}");
    }
}
