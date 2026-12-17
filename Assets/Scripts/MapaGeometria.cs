using UnityEngine;

namespace DetectiveMascotas
{
    internal static class MapaGeometria
    {
        // Natural Earth 1:110m. El orden corresponde al catálogo de países.
        internal static readonly Vector2[] Centros =
        {
            new Vector2(29.900f, 30.850f), // ALB
            new Vector2(23.660f, 20.900f), // DEU
            new Vector2(17.940f, 29.450f), // AND
            new Vector2(46.085f, 31.750f), // ARM
            new Vector2(26.130f, 24.450f), // AUT
            new Vector2(48.100f, 31.700f), // AZE
            new Vector2(19.922f, 21.370f), // BEL
            new Vector2(35.100f, 18.450f), // BLR
            new Vector2(28.470f, 27.850f), // BIH
            new Vector2(33.280f, 29.300f), // BGR
            new Vector2(26.975f, 22.150f), // CZE
            new Vector2(38.513f, 36.950f), // CYP
            new Vector2(27.495f, 26.700f), // HRV
            new Vector2(23.107f, 15.850f), // DNK
            new Vector2(29.607f, 23.300f), // SVK
            new Vector2(26.540f, 25.860f), // SVN
            new Vector2(14.430f, 31.900f), // ESP
            new Vector2(33.670f, 13.300f), // EST
            new Vector2(33.865f, 9.000f), // FIN
            new Vector2(18.297f, 25.350f), // FRA
            new Vector2(45.143f, 29.800f), // GEO
            new Vector2(31.363f, 32.950f), // GRC
            new Vector2(29.510f, 24.900f), // HUN
            new Vector2(11.700f, 18.850f), // IRL
            new Vector2(4.550f, 7.100f), // ISL
            new Vector2(24.928f, 28.900f), // ITA
            new Vector2(50.895f, 22.700f), // KAZ
            new Vector2(30.485f, 29.370f), // KOS
            new Vector2(33.215f, 15.100f), // LVA
            new Vector2(23.107f, 24.840f), // LIE
            new Vector2(32.370f, 16.750f), // LTU
            new Vector2(20.865f, 22.220f), // LUX
            new Vector2(31.038f, 30.390f), // MKD
            new Vector2(26.286f, 36.100f), // MLT
            new Vector2(35.418f, 24.850f), // MDA
            new Vector2(21.723f, 28.260f), // MCO
            new Vector2(29.413f, 29.300f), // MNE
            new Vector2(23.400f, 10.000f), // NOR
            new Vector2(20.312f, 19.800f), // NLD
            new Vector2(29.380f, 19.840f), // POL
            new Vector2(11.544f, 32.400f), // PRT
            new Vector2(15.145f, 17.650f), // GBR
            new Vector2(33.280f, 26.150f), // ROU
            new Vector2(41.275f, 15.500f), // RUS
            new Vector2(24.999f, 28.060f), // SMR
            new Vector2(30.387f, 27.750f), // SRB
            new Vector2(27.365f, 10.000f), // SWE
            new Vector2(22.198f, 25.200f), // CHE
            new Vector2(38.610f, 32.800f), // TUR
            new Vector2(36.595f, 23.000f), // UKR
            new Vector2(24.993f, 30.100f), // VAT
        };

        internal static readonly Vector2[][][] Contornos =
        {
            new Vector2[][] // ALB
            {
                new Vector2[]
                {
                    new Vector2(30.562f, 31.158f), new Vector2(30.551f, 31.420f), new Vector2(30.338f, 31.564f), new Vector2(30.300f, 31.889f),
                    new Vector2(29.998f, 32.375f), new Vector2(29.886f, 32.306f), new Vector2(29.874f, 32.086f), new Vector2(29.514f, 31.749f),
                    new Vector2(29.458f, 31.273f), new Vector2(29.512f, 30.591f), new Vector2(29.600f, 30.280f), new Vector2(29.490f, 30.122f),
                    new Vector2(29.448f, 29.804f), new Vector2(29.729f, 29.311f), new Vector2(29.771f, 29.499f), new Vector2(29.947f, 29.411f),
                    new Vector2(30.085f, 29.680f), new Vector2(30.239f, 29.782f), new Vector2(30.284f, 30.144f), new Vector2(30.202f, 30.484f),
                    new Vector2(30.293f, 30.914f),
                },
            },
            new Vector2[][] // DEU
            {
                new Vector2[]
                {
                    new Vector2(26.079f, 18.244f), new Vector2(26.229f, 18.752f), new Vector2(26.048f, 19.019f), new Vector2(26.285f, 19.374f),
                    new Vector2(26.446f, 19.909f), new Vector2(26.395f, 20.255f), new Vector2(26.661f, 20.893f), new Vector2(26.371f, 20.998f),
                    new Vector2(26.200f, 20.882f), new Vector2(26.037f, 21.074f), new Vector2(25.569f, 21.267f), new Vector2(25.328f, 21.515f),
                    new Vector2(24.855f, 21.734f), new Vector2(24.970f, 22.032f), new Vector2(25.040f, 22.453f), new Vector2(25.370f, 22.693f),
                    new Vector2(25.737f, 23.123f), new Vector2(25.508f, 23.584f), new Vector2(25.274f, 23.711f), new Vector2(25.367f, 24.362f),
                    new Vector2(25.307f, 24.532f), new Vector2(25.103f, 24.327f), new Vector2(24.792f, 24.296f), new Vector2(24.326f, 24.476f),
                    new Vector2(23.753f, 24.433f), new Vector2(23.661f, 24.697f), new Vector2(23.332f, 24.420f), new Vector2(23.137f, 24.476f),
                    new Vector2(22.440f, 24.169f), new Vector2(22.307f, 24.386f), new Vector2(21.754f, 24.379f), new Vector2(21.836f, 23.667f),
                    new Vector2(22.164f, 22.983f), new Vector2(21.228f, 22.798f), new Vector2(20.921f, 22.536f), new Vector2(20.959f, 22.098f),
                    new Vector2(20.828f, 21.873f), new Vector2(20.903f, 21.196f), new Vector2(20.793f, 20.148f), new Vector2(21.183f, 20.148f),
                    new Vector2(21.347f, 19.772f), new Vector2(21.509f, 18.856f), new Vector2(21.389f, 18.518f), new Vector2(21.516f, 18.306f),
                    new Vector2(22.059f, 18.252f), new Vector2(22.180f, 18.472f), new Vector2(22.620f, 17.980f), new Vector2(22.473f, 17.604f),
                    new Vector2(22.442f, 17.037f), new Vector2(22.934f, 17.169f), new Vector2(23.350f, 17.017f), new Vector2(23.360f, 17.403f),
                    new Vector2(24.017f, 17.636f), new Vector2(24.010f, 17.992f), new Vector2(24.672f, 17.804f), new Vector2(25.037f, 17.530f),
                    new Vector2(25.770f, 17.924f),
                },
            },
            System.Array.Empty<Vector2[]>(), // AND
            new Vector2[][] // ARM
            {
                new Vector2[]
                {
                    new Vector2(47.130f, 33.230f), new Vector2(46.893f, 33.258f), new Vector2(46.629f, 32.680f), new Vector2(46.631f, 32.526f),
                    new Vector2(46.343f, 32.529f), new Vector2(46.151f, 32.260f), new Vector2(46.016f, 32.287f), new Vector2(45.761f, 31.996f),
                    new Vector2(45.276f, 31.747f), new Vector2(45.339f, 31.260f), new Vector2(45.229f, 30.907f), new Vector2(46.133f, 30.752f),
                    new Vector2(46.266f, 31.014f), new Vector2(46.514f, 31.188f), new Vector2(46.383f, 31.439f), new Vector2(46.729f, 31.781f),
                    new Vector2(46.547f, 32.101f), new Vector2(46.823f, 32.372f), new Vector2(47.113f, 32.536f),
                },
            },
            new Vector2[][] // AUT
            {
                new Vector2[]
                {
                    new Vector2(27.937f, 23.877f), new Vector2(27.888f, 24.285f), new Vector2(27.523f, 24.288f), new Vector2(27.647f, 24.505f),
                    new Vector2(27.431f, 25.148f), new Vector2(27.307f, 25.317f), new Vector2(26.739f, 25.341f), new Vector2(26.411f, 25.567f),
                    new Vector2(25.875f, 25.491f), new Vector2(24.944f, 25.232f), new Vector2(24.799f, 24.885f), new Vector2(24.158f, 25.058f),
                    new Vector2(24.083f, 25.249f), new Vector2(23.687f, 25.107f), new Vector2(23.355f, 25.080f), new Vector2(23.062f, 24.897f),
                    new Vector2(23.161f, 24.652f), new Vector2(23.137f, 24.476f), new Vector2(23.332f, 24.420f), new Vector2(23.661f, 24.697f),
                    new Vector2(23.753f, 24.433f), new Vector2(24.326f, 24.476f), new Vector2(24.792f, 24.296f), new Vector2(25.103f, 24.327f),
                    new Vector2(25.307f, 24.532f), new Vector2(25.367f, 24.362f), new Vector2(25.274f, 23.711f), new Vector2(25.508f, 23.584f),
                    new Vector2(25.737f, 23.123f), new Vector2(26.219f, 23.445f), new Vector2(26.587f, 23.035f), new Vector2(26.816f, 22.961f),
                    new Vector2(27.319f, 23.266f), new Vector2(27.625f, 23.215f), new Vector2(27.925f, 23.403f), new Vector2(27.871f, 23.530f),
                },
            },
            new Vector2[][] // AZE
            {
                new Vector2[]
                {
                    new Vector2(47.064f, 30.139f), new Vector2(47.247f, 30.173f), new Vector2(47.694f, 30.781f), new Vector2(47.979f, 30.848f),
                    new Vector2(48.091f, 30.594f), new Vector2(48.480f, 30.192f), new Vector2(48.821f, 30.718f), new Vector2(49.151f, 31.427f),
                    new Vector2(49.456f, 31.474f), new Vector2(49.654f, 31.744f), new Vector2(49.121f, 31.823f), new Vector2(49.006f, 32.600f),
                    new Vector2(48.894f, 32.950f), new Vector2(48.658f, 33.184f), new Vector2(48.674f, 33.680f), new Vector2(48.513f, 33.729f),
                    new Vector2(48.108f, 33.206f), new Vector2(48.330f, 32.712f), new Vector2(48.138f, 32.417f), new Vector2(47.895f, 32.492f),
                    new Vector2(47.130f, 33.230f), new Vector2(47.113f, 32.536f), new Vector2(46.823f, 32.372f), new Vector2(46.547f, 32.101f),
                    new Vector2(46.729f, 31.781f), new Vector2(46.383f, 31.439f), new Vector2(46.514f, 31.188f), new Vector2(46.266f, 31.014f),
                    new Vector2(46.133f, 30.752f), new Vector2(46.292f, 30.589f), new Vector2(46.776f, 30.875f), new Vector2(47.125f, 30.936f),
                    new Vector2(47.214f, 30.818f), new Vector2(46.896f, 30.278f),
                },
                new Vector2[]
                {
                    new Vector2(46.893f, 33.258f), new Vector2(46.449f, 33.126f), new Vector2(46.119f, 32.664f), new Vector2(46.016f, 32.287f),
                    new Vector2(46.151f, 32.260f), new Vector2(46.343f, 32.529f), new Vector2(46.631f, 32.526f), new Vector2(46.629f, 32.680f),
                },
            },
            new Vector2[][] // BEL
            {
                new Vector2[]
                {
                    new Vector2(20.903f, 21.196f), new Vector2(20.828f, 21.873f), new Vector2(20.659f, 21.910f), new Vector2(20.589f, 22.470f),
                    new Vector2(20.020f, 22.015f), new Vector2(19.686f, 22.093f), new Vector2(19.232f, 21.620f), new Vector2(18.930f, 21.219f),
                    new Vector2(18.628f, 21.202f), new Vector2(18.535f, 20.852f), new Vector2(19.054f, 20.654f), new Vector2(19.531f, 20.734f),
                    new Vector2(20.133f, 20.525f), new Vector2(20.545f, 20.962f),
                },
            },
            new Vector2[][] // BLR
            {
                new Vector2[]
                {
                    new Vector2(35.214f, 15.830f), new Vector2(35.900f, 16.082f), new Vector2(35.991f, 16.329f), new Vector2(36.333f, 16.211f),
                    new Vector2(36.969f, 16.450f), new Vector2(37.032f, 16.918f), new Vector2(36.892f, 17.188f), new Vector2(37.299f, 17.843f),
                    new Vector2(37.564f, 18.025f), new Vector2(37.526f, 18.207f), new Vector2(37.964f, 18.383f), new Vector2(38.151f, 18.648f),
                    new Vector2(37.898f, 18.867f), new Vector2(37.374f, 18.833f), new Vector2(37.248f, 18.926f), new Vector2(37.402f, 19.258f),
                    new Vector2(37.561f, 19.899f), new Vector2(37.002f, 19.958f), new Vector2(36.803f, 20.177f), new Vector2(36.761f, 20.681f),
                    new Vector2(36.501f, 20.585f), new Vector2(35.916f, 20.632f), new Vector2(35.745f, 20.398f), new Vector2(35.502f, 20.573f),
                    new Vector2(35.256f, 20.427f), new Vector2(34.746f, 20.407f), new Vector2(34.021f, 20.168f), new Vector2(33.363f, 20.089f),
                    new Vector2(32.860f, 20.112f), new Vector2(32.504f, 20.383f), new Vector2(32.193f, 20.422f), new Vector2(32.179f, 19.977f),
                    new Vector2(31.980f, 19.513f), new Vector2(32.369f, 19.308f), new Vector2(32.373f, 18.911f), new Vector2(32.193f, 18.530f),
                    new Vector2(32.165f, 18.088f), new Vector2(32.792f, 18.095f), new Vector2(33.499f, 17.717f), new Vector2(33.649f, 17.154f),
                    new Vector2(34.182f, 16.832f), new Vector2(34.121f, 16.385f), new Vector2(34.517f, 16.216f),
                },
            },
            new Vector2[][] // BIH
            {
                new Vector2[]
                {
                    new Vector2(28.964f, 29.350f), new Vector2(28.388f, 28.971f), new Vector2(28.143f, 28.553f), new Vector2(27.895f, 28.333f),
                    new Vector2(27.597f, 27.959f), new Vector2(27.455f, 27.649f), new Vector2(27.136f, 27.180f), new Vector2(27.274f, 26.766f),
                    new Vector2(27.506f, 26.996f), new Vector2(27.647f, 26.788f), new Vector2(27.951f, 26.766f), new Vector2(28.510f, 26.932f),
                    new Vector2(28.959f, 26.918f), new Vector2(29.254f, 27.140f), new Vector2(29.488f, 27.136f), new Vector2(29.327f, 27.577f),
                    new Vector2(29.640f, 27.961f), new Vector2(29.544f, 28.431f), new Vector2(29.392f, 28.477f), new Vector2(29.271f, 28.567f),
                    new Vector2(29.060f, 28.800f),
                },
            },
            new Vector2[][] // BGR
            {
                new Vector2[]
                {
                    new Vector2(31.627f, 27.764f), new Vector2(31.814f, 28.176f), new Vector2(32.067f, 28.103f), new Vector2(32.565f, 28.259f),
                    new Vector2(33.520f, 28.311f), new Vector2(33.843f, 28.057f), new Vector2(34.608f, 27.824f), new Vector2(35.081f, 28.188f),
                    new Vector2(35.462f, 28.292f), new Vector2(35.125f, 28.707f), new Vector2(34.889f, 29.421f), new Vector2(35.097f, 29.992f),
                    new Vector2(34.538f, 29.858f), new Vector2(33.876f, 30.173f), new Vector2(33.869f, 30.671f), new Vector2(33.279f, 30.765f),
                    new Vector2(32.820f, 30.417f), new Vector2(32.301f, 30.691f), new Vector2(31.819f, 30.662f), new Vector2(31.772f, 30.000f),
                    new Vector2(31.447f, 29.680f), new Vector2(31.554f, 29.538f), new Vector2(31.484f, 29.420f), new Vector2(31.594f, 29.102f),
                    new Vector2(31.840f, 28.788f), new Vector2(31.524f, 28.357f), new Vector2(31.468f, 27.991f),
                },
            },
            new Vector2[][] // CZE
            {
                new Vector2[]
                {
                    new Vector2(26.661f, 20.893f), new Vector2(26.970f, 21.216f), new Vector2(27.455f, 21.302f), new Vector2(27.415f, 21.578f),
                    new Vector2(27.768f, 21.785f), new Vector2(27.864f, 21.526f), new Vector2(28.311f, 21.637f), new Vector2(28.372f, 21.950f),
                    new Vector2(28.856f, 22.011f), new Vector2(29.154f, 22.504f), new Vector2(28.962f, 22.506f), new Vector2(28.861f, 22.685f),
                    new Vector2(28.711f, 22.729f), new Vector2(28.669f, 22.956f), new Vector2(28.543f, 23.003f), new Vector2(28.526f, 23.096f),
                    new Vector2(28.304f, 23.200f), new Vector2(28.016f, 23.183f), new Vector2(27.925f, 23.403f), new Vector2(27.625f, 23.215f),
                    new Vector2(27.319f, 23.266f), new Vector2(26.816f, 22.961f), new Vector2(26.587f, 23.035f), new Vector2(26.219f, 23.445f),
                    new Vector2(25.737f, 23.123f), new Vector2(25.370f, 22.693f), new Vector2(25.040f, 22.453f), new Vector2(24.970f, 22.032f),
                    new Vector2(24.855f, 21.734f), new Vector2(25.328f, 21.515f), new Vector2(25.569f, 21.267f), new Vector2(26.037f, 21.074f),
                    new Vector2(26.200f, 20.882f), new Vector2(26.371f, 20.998f),
                },
            },
            new Vector2[][] // CYP
            {
                new Vector2[]
                {
                    new Vector2(38.177f, 36.860f), new Vector2(38.298f, 36.913f), new Vector2(38.474f, 36.826f), new Vector2(38.600f, 36.837f),
                    new Vector2(38.647f, 36.899f), new Vector2(38.659f, 36.999f), new Vector2(38.691f, 36.962f), new Vector2(38.790f, 36.982f),
                    new Vector2(38.914f, 36.906f), new Vector2(38.984f, 36.941f), new Vector2(39.003f, 37.023f), new Vector2(38.336f, 37.429f),
                    new Vector2(38.018f, 37.299f), new Vector2(37.868f, 36.897f),
                },
                new Vector2[]
                {
                    new Vector2(38.177f, 36.860f), new Vector2(38.221f, 36.855f), new Vector2(38.315f, 36.613f), new Vector2(38.783f, 36.627f),
                    new Vector2(39.375f, 36.329f), new Vector2(38.935f, 36.754f), new Vector2(38.984f, 36.941f), new Vector2(38.914f, 36.906f),
                    new Vector2(38.790f, 36.982f), new Vector2(38.691f, 36.962f), new Vector2(38.659f, 36.999f), new Vector2(38.647f, 36.899f),
                    new Vector2(38.600f, 36.837f), new Vector2(38.474f, 36.826f), new Vector2(38.298f, 36.913f),
                },
            },
            new Vector2[][] // HRV
            {
                new Vector2[]
                {
                    new Vector2(27.668f, 25.496f), new Vector2(27.874f, 25.620f), new Vector2(28.360f, 26.048f), new Vector2(28.896f, 26.241f),
                    new Vector2(29.139f, 26.090f), new Vector2(29.296f, 26.478f), new Vector2(29.505f, 26.764f), new Vector2(29.254f, 27.140f),
                    new Vector2(28.959f, 26.918f), new Vector2(28.510f, 26.932f), new Vector2(27.951f, 26.766f), new Vector2(27.647f, 26.788f),
                    new Vector2(27.506f, 26.996f), new Vector2(27.274f, 26.766f), new Vector2(27.136f, 27.180f), new Vector2(27.455f, 27.649f),
                    new Vector2(27.597f, 27.959f), new Vector2(27.895f, 28.333f), new Vector2(28.143f, 28.553f), new Vector2(28.388f, 28.971f),
                    new Vector2(28.964f, 29.350f), new Vector2(28.891f, 29.520f), new Vector2(28.281f, 29.151f), new Vector2(27.904f, 28.790f),
                    new Vector2(27.310f, 28.492f), new Vector2(26.764f, 27.758f), new Vector2(26.895f, 27.681f), new Vector2(26.598f, 27.262f),
                    new Vector2(26.587f, 26.923f), new Vector2(26.168f, 26.766f), new Vector2(25.969f, 27.197f), new Vector2(25.777f, 26.862f),
                    new Vector2(25.791f, 26.515f), new Vector2(25.814f, 26.500f), new Vector2(26.268f, 26.534f), new Vector2(26.388f, 26.365f),
                    new Vector2(26.608f, 26.529f), new Vector2(26.863f, 26.547f), new Vector2(26.860f, 26.268f), new Vector2(27.087f, 26.167f),
                    new Vector2(27.150f, 25.762f),
                },
            },
            new Vector2[][] // DNK
            {
                new Vector2[]
                {
                    new Vector2(23.350f, 17.017f), new Vector2(22.934f, 17.169f), new Vector2(22.442f, 17.037f), new Vector2(22.178f, 16.482f),
                    new Vector2(22.159f, 15.460f), new Vector2(22.267f, 15.190f), new Vector2(22.454f, 14.891f), new Vector2(23.025f, 14.828f),
                    new Vector2(23.254f, 14.552f), new Vector2(23.776f, 14.270f), new Vector2(23.755f, 14.784f), new Vector2(23.563f, 15.109f),
                    new Vector2(23.640f, 15.390f), new Vector2(23.994f, 15.541f), new Vector2(23.835f, 15.918f), new Vector2(23.640f, 15.810f),
                    new Vector2(23.172f, 16.529f),
                },
                new Vector2[]
                {
                    new Vector2(24.941f, 15.889f), new Vector2(25.147f, 16.390f), new Vector2(24.759f, 17.199f), new Vector2(24.078f, 16.636f),
                    new Vector2(23.987f, 16.219f),
                },
            },
            new Vector2[][] // SVK
            {
                new Vector2[]
                {
                    new Vector2(31.564f, 22.914f), new Vector2(31.384f, 23.174f), new Vector2(31.255f, 23.577f), new Vector2(31.117f, 23.680f),
                    new Vector2(30.422f, 23.376f), new Vector2(30.209f, 23.437f), new Vector2(30.054f, 23.672f), new Vector2(29.750f, 23.797f),
                    new Vector2(29.680f, 23.733f), new Vector2(29.364f, 23.888f), new Vector2(29.104f, 23.919f), new Vector2(29.053f, 24.119f),
                    new Vector2(28.508f, 24.242f), new Vector2(28.267f, 24.132f), new Vector2(27.937f, 23.877f), new Vector2(27.871f, 23.530f),
                    new Vector2(27.925f, 23.403f), new Vector2(28.016f, 23.183f), new Vector2(28.304f, 23.200f), new Vector2(28.526f, 23.096f),
                    new Vector2(28.543f, 23.003f), new Vector2(28.669f, 22.956f), new Vector2(28.711f, 22.729f), new Vector2(28.861f, 22.685f),
                    new Vector2(28.962f, 22.506f), new Vector2(29.154f, 22.504f), new Vector2(29.191f, 22.565f), new Vector2(29.458f, 22.428f),
                    new Vector2(29.785f, 22.783f), new Vector2(30.171f, 22.568f), new Vector2(30.478f, 22.671f), new Vector2(30.946f, 22.529f),
                },
            },
            new Vector2[][] // SVN
            {
                new Vector2[]
                {
                    new Vector2(25.875f, 25.491f), new Vector2(26.411f, 25.567f), new Vector2(26.739f, 25.341f), new Vector2(27.307f, 25.317f),
                    new Vector2(27.431f, 25.148f), new Vector2(27.541f, 25.158f), new Vector2(27.668f, 25.496f), new Vector2(27.150f, 25.762f),
                    new Vector2(27.087f, 26.167f), new Vector2(26.860f, 26.268f), new Vector2(26.863f, 26.547f), new Vector2(26.608f, 26.529f),
                    new Vector2(26.388f, 26.365f), new Vector2(26.268f, 26.534f), new Vector2(25.814f, 26.500f), new Vector2(25.959f, 26.409f),
                    new Vector2(25.803f, 25.984f),
                },
            },
            new Vector2[][] // ESP
            {
                new Vector2[]
                {
                    new Vector2(12.055f, 34.902f), new Vector2(12.001f, 34.572f), new Vector2(12.242f, 34.196f), new Vector2(12.331f, 33.924f),
                    new Vector2(12.106f, 33.627f), new Vector2(12.287f, 32.971f), new Vector2(12.027f, 32.370f), new Vector2(12.308f, 32.289f),
                    new Vector2(12.333f, 31.815f), new Vector2(12.439f, 31.669f), new Vector2(12.446f, 30.889f), new Vector2(12.748f, 30.618f),
                    new Vector2(12.565f, 30.117f), new Vector2(12.186f, 30.082f), new Vector2(12.076f, 30.208f), new Vector2(11.692f, 30.208f),
                    new Vector2(11.528f, 29.719f), new Vector2(11.264f, 29.865f), new Vector2(11.028f, 30.119f), new Vector2(11.060f, 29.408f),
                    new Vector2(10.794f, 28.973f), new Vector2(11.713f, 28.252f), new Vector2(12.509f, 28.431f), new Vector2(13.382f, 28.426f),
                    new Vector2(14.074f, 28.597f), new Vector2(14.613f, 28.545f), new Vector2(15.663f, 28.577f), new Vector2(15.923f, 28.966f),
                    new Vector2(17.119f, 29.420f), new Vector2(17.355f, 29.205f), new Vector2(18.088f, 29.657f), new Vector2(18.841f, 29.526f),
                    new Vector2(18.876f, 30.109f), new Vector2(18.261f, 30.774f), new Vector2(17.428f, 30.985f), new Vector2(17.369f, 31.322f),
                    new Vector2(16.969f, 31.876f), new Vector2(16.719f, 32.690f), new Vector2(16.971f, 33.262f), new Vector2(16.597f, 33.707f),
                    new Vector2(16.457f, 34.357f), new Vector2(15.965f, 34.557f), new Vector2(15.504f, 35.325f), new Vector2(14.680f, 35.340f),
                    new Vector2(14.060f, 35.322f), new Vector2(13.653f, 35.675f), new Vector2(13.405f, 36.053f), new Vector2(13.087f, 35.970f),
                    new Vector2(12.846f, 35.633f), new Vector2(12.661f, 35.058f),
                },
            },
            new Vector2[][] // EST
            {
                new Vector2[]
                {
                    new Vector2(35.088f, 12.525f), new Vector2(35.186f, 12.699f), new Vector2(34.723f, 13.276f), new Vector2(34.917f, 14.209f),
                    new Vector2(34.636f, 14.525f), new Vector2(34.100f, 14.524f), new Vector2(33.541f, 14.153f), new Vector2(33.258f, 14.029f),
                    new Vector2(32.703f, 14.207f), new Vector2(32.778f, 13.616f), new Vector2(32.540f, 13.743f), new Vector2(32.128f, 13.388f),
                    new Vector2(32.072f, 12.812f), new Vector2(32.893f, 12.535f), new Vector2(33.712f, 12.389f), new Vector2(34.416f, 12.553f),
                },
            },
            new Vector2[][] // FIN
            {
                new Vector2[]
                {
                    new Vector2(35.486f, 2.935f), new Vector2(35.390f, 3.635f), new Vector2(36.384f, 4.302f), new Vector2(35.785f, 5.055f),
                    new Vector2(36.541f, 6.194f), new Vector2(36.103f, 7.051f), new Vector2(36.688f, 7.796f), new Vector2(36.424f, 8.447f),
                    new Vector2(37.386f, 9.133f), new Vector2(37.140f, 9.642f), new Vector2(36.536f, 10.219f), new Vector2(35.146f, 11.497f),
                    new Vector2(33.967f, 11.577f), new Vector2(32.823f, 11.942f), new Vector2(31.765f, 12.154f), new Vector2(31.388f, 11.607f),
                    new Vector2(30.759f, 11.281f), new Vector2(30.904f, 10.296f), new Vector2(30.588f, 9.393f), new Vector2(30.899f, 8.809f),
                    new Vector2(31.489f, 8.182f), new Vector2(32.975f, 7.098f), new Vector2(33.408f, 6.888f), new Vector2(33.342f, 6.465f),
                    new Vector2(32.437f, 5.993f), new Vector2(32.219f, 5.604f), new Vector2(32.200f, 4.064f), new Vector2(31.187f, 3.383f),
                    new Vector2(30.319f, 2.894f), new Vector2(30.710f, 2.630f), new Vector2(31.433f, 3.158f), new Vector2(32.280f, 3.109f),
                    new Vector2(32.977f, 3.351f), new Vector2(33.597f, 2.907f), new Vector2(33.918f, 2.175f), new Vector2(34.926f, 1.836f),
                    new Vector2(35.759f, 2.234f),
                },
            },
            new Vector2[][] // FRA
            {
                new Vector2[]
                {
                    new Vector2(20.921f, 22.536f), new Vector2(21.228f, 22.798f), new Vector2(22.164f, 22.983f), new Vector2(21.836f, 23.667f),
                    new Vector2(21.754f, 24.379f), new Vector2(21.574f, 24.550f), new Vector2(21.279f, 24.459f), new Vector2(21.300f, 24.713f),
                    new Vector2(20.825f, 25.275f), new Vector2(20.814f, 25.727f), new Vector2(21.125f, 25.571f), new Vector2(21.347f, 26.009f),
                    new Vector2(21.321f, 26.292f), new Vector2(21.513f, 26.668f), new Vector2(21.286f, 26.972f), new Vector2(21.455f, 27.746f),
                    new Vector2(21.808f, 27.873f), new Vector2(21.733f, 28.306f), new Vector2(21.144f, 28.871f), new Vector2(19.861f, 28.601f),
                    new Vector2(18.916f, 28.925f), new Vector2(18.841f, 29.526f), new Vector2(18.088f, 29.657f), new Vector2(17.355f, 29.205f),
                    new Vector2(17.119f, 29.420f), new Vector2(15.923f, 28.966f), new Vector2(15.663f, 28.577f), new Vector2(16.000f, 27.978f),
                    new Vector2(16.124f, 25.986f), new Vector2(15.453f, 24.936f), new Vector2(14.973f, 24.430f), new Vector2(13.981f, 24.046f),
                    new Vector2(13.915f, 23.316f), new Vector2(14.758f, 23.098f), new Vector2(15.848f, 23.355f), new Vector2(15.642f, 22.223f),
                    new Vector2(16.258f, 22.653f), new Vector2(17.769f, 21.873f), new Vector2(17.966f, 21.053f), new Vector2(18.535f, 20.852f),
                    new Vector2(18.628f, 21.202f), new Vector2(18.930f, 21.219f), new Vector2(19.232f, 21.620f), new Vector2(19.686f, 22.093f),
                    new Vector2(20.020f, 22.015f), new Vector2(20.589f, 22.470f), new Vector2(20.734f, 22.558f),
                },
                new Vector2[]
                {
                    new Vector2(22.585f, 29.372f), new Vector2(23.004f, 28.990f), new Vector2(23.114f, 29.848f), new Vector2(22.899f, 30.620f),
                    new Vector2(22.604f, 30.417f), new Vector2(22.454f, 29.743f),
                },
            },
            new Vector2[][] // GEO
            {
                new Vector2[]
                {
                    new Vector2(42.871f, 28.565f), new Vector2(42.950f, 28.447f), new Vector2(43.500f, 28.617f), new Vector2(44.457f, 28.780f),
                    new Vector2(45.342f, 29.259f), new Vector2(45.454f, 29.445f), new Vector2(45.850f, 29.288f), new Vector2(46.456f, 29.498f),
                    new Vector2(46.655f, 29.907f), new Vector2(47.064f, 30.139f), new Vector2(46.896f, 30.278f), new Vector2(47.214f, 30.818f),
                    new Vector2(47.125f, 30.936f), new Vector2(46.776f, 30.875f), new Vector2(46.292f, 30.589f), new Vector2(46.133f, 30.752f),
                    new Vector2(45.229f, 30.907f), new Vector2(44.602f, 30.417f), new Vector2(43.910f, 30.464f), new Vector2(44.008f, 30.038f),
                    new Vector2(43.844f, 29.355f), new Vector2(43.470f, 28.986f), new Vector2(43.109f, 28.871f),
                },
            },
            new Vector2[][] // GRC
            {
                new Vector2[]
                {
                    new Vector2(33.988f, 36.699f), new Vector2(33.906f, 36.996f), new Vector2(32.970f, 37.080f), new Vector2(32.977f, 36.914f),
                    new Vector2(32.184f, 36.720f), new Vector2(32.306f, 36.295f), new Vector2(32.661f, 36.632f), new Vector2(33.167f, 36.574f),
                    new Vector2(33.651f, 36.645f), new Vector2(33.635f, 36.820f),
                },
                new Vector2[]
                {
                    new Vector2(31.819f, 30.662f), new Vector2(32.301f, 30.691f), new Vector2(32.820f, 30.417f), new Vector2(33.279f, 30.765f),
                    new Vector2(33.869f, 30.671f), new Vector2(33.876f, 30.173f), new Vector2(34.192f, 30.439f), new Vector2(33.990f, 31.063f),
                    new Vector2(33.836f, 31.177f), new Vector2(33.440f, 31.148f), new Vector2(33.101f, 31.053f), new Vector2(32.315f, 31.314f),
                    new Vector2(32.764f, 31.876f), new Vector2(32.434f, 32.038f), new Vector2(32.074f, 32.040f), new Vector2(31.730f, 31.524f),
                    new Vector2(31.608f, 31.744f), new Vector2(31.753f, 32.341f), new Vector2(32.079f, 32.810f), new Vector2(31.833f, 33.028f),
                    new Vector2(32.196f, 33.490f), new Vector2(32.516f, 33.780f), new Vector2(32.526f, 34.345f), new Vector2(31.924f, 34.079f),
                    new Vector2(32.116f, 34.590f), new Vector2(31.704f, 34.695f), new Vector2(31.950f, 35.577f), new Vector2(31.519f, 35.591f),
                    new Vector2(30.986f, 35.156f), new Vector2(30.742f, 34.355f), new Vector2(30.628f, 33.690f), new Vector2(30.375f, 33.230f),
                    new Vector2(30.040f, 32.659f), new Vector2(29.998f, 32.375f), new Vector2(30.300f, 31.889f), new Vector2(30.338f, 31.564f),
                    new Vector2(30.551f, 31.420f), new Vector2(30.562f, 31.158f), new Vector2(30.988f, 31.068f), new Vector2(31.236f, 30.850f),
                    new Vector2(31.587f, 30.870f), new Vector2(31.695f, 30.696f),
                },
            },
            new Vector2[][] // HUN
            {
                new Vector2[]
                {
                    new Vector2(31.255f, 23.577f), new Vector2(31.618f, 23.850f), new Vector2(31.662f, 24.119f), new Vector2(31.264f, 24.327f),
                    new Vector2(30.958f, 25.006f), new Vector2(30.565f, 25.684f), new Vector2(30.043f, 25.872f), new Vector2(29.638f, 25.828f),
                    new Vector2(29.139f, 26.090f), new Vector2(28.896f, 26.241f), new Vector2(28.360f, 26.048f), new Vector2(27.874f, 25.620f),
                    new Vector2(27.668f, 25.496f), new Vector2(27.541f, 25.158f), new Vector2(27.431f, 25.148f), new Vector2(27.647f, 24.505f),
                    new Vector2(27.523f, 24.288f), new Vector2(27.888f, 24.285f), new Vector2(27.937f, 23.877f), new Vector2(28.267f, 24.132f),
                    new Vector2(28.508f, 24.242f), new Vector2(29.053f, 24.119f), new Vector2(29.104f, 23.919f), new Vector2(29.364f, 23.888f),
                    new Vector2(29.680f, 23.733f), new Vector2(29.750f, 23.797f), new Vector2(30.054f, 23.672f), new Vector2(30.209f, 23.437f),
                    new Vector2(30.422f, 23.376f), new Vector2(31.117f, 23.680f),
                },
            },
            new Vector2[][] // IRL
            {
                new Vector2[]
                {
                    new Vector2(12.872f, 18.132f), new Vector2(12.979f, 18.846f), new Vector2(12.488f, 19.740f), new Vector2(11.334f, 20.331f),
                    new Vector2(10.415f, 20.180f), new Vector2(10.941f, 19.136f), new Vector2(10.602f, 18.119f), new Vector2(11.486f, 17.335f),
                    new Vector2(11.978f, 16.868f), new Vector2(12.111f, 17.404f), new Vector2(11.978f, 17.941f), new Vector2(12.380f, 17.926f),
                },
            },
            new Vector2[][] // ISL
            {
                new Vector2[]
                {
                    new Vector2(7.469f, 5.544f), new Vector2(7.319f, 6.191f), new Vector2(8.054f, 6.873f), new Vector2(7.209f, 7.636f),
                    new Vector2(5.334f, 8.322f), new Vector2(4.773f, 8.503f), new Vector2(3.919f, 8.356f), new Vector2(2.105f, 8.039f),
                    new Vector2(2.744f, 7.598f), new Vector2(1.328f, 7.108f), new Vector2(2.480f, 6.915f), new Vector2(2.452f, 6.621f),
                    new Vector2(1.087f, 6.389f), new Vector2(1.527f, 5.737f), new Vector2(2.512f, 5.590f), new Vector2(3.526f, 6.267f),
                    new Vector2(4.513f, 5.724f), new Vector2(5.330f, 6.007f), new Vector2(6.390f, 5.473f),
                },
            },
            new Vector2[][] // ITA
            {
                new Vector2[]
                {
                    new Vector2(23.687f, 25.107f), new Vector2(24.083f, 25.249f), new Vector2(24.158f, 25.058f), new Vector2(24.799f, 24.885f),
                    new Vector2(24.944f, 25.232f), new Vector2(25.875f, 25.491f), new Vector2(25.803f, 25.984f), new Vector2(25.959f, 26.409f),
                    new Vector2(25.442f, 26.263f), new Vector2(24.913f, 26.619f), new Vector2(24.949f, 27.114f), new Vector2(24.869f, 27.399f),
                    new Vector2(25.082f, 27.908f), new Vector2(25.693f, 28.413f), new Vector2(26.020f, 29.239f), new Vector2(26.743f, 30.044f),
                    new Vector2(27.251f, 30.039f), new Vector2(27.410f, 30.259f), new Vector2(27.228f, 30.459f), new Vector2(27.810f, 30.821f),
                    new Vector2(28.288f, 31.122f), new Vector2(28.845f, 31.644f), new Vector2(28.913f, 31.832f), new Vector2(28.791f, 32.189f),
                    new Vector2(28.430f, 31.722f), new Vector2(27.864f, 31.557f), new Vector2(27.593f, 32.204f), new Vector2(28.061f, 32.575f),
                    new Vector2(27.984f, 33.098f), new Vector2(27.712f, 33.157f), new Vector2(27.366f, 34.013f), new Vector2(27.094f, 34.091f),
                    new Vector2(27.097f, 33.785f), new Vector2(27.230f, 33.248f), new Vector2(27.370f, 33.035f), new Vector2(27.118f, 32.456f),
                    new Vector2(26.919f, 31.952f), new Vector2(26.650f, 31.827f), new Vector2(26.458f, 31.395f), new Vector2(26.039f, 31.214f),
                    new Vector2(25.758f, 30.811f), new Vector2(25.276f, 30.747f), new Vector2(24.768f, 30.295f), new Vector2(24.174f, 29.645f),
                    new Vector2(23.732f, 29.069f), new Vector2(23.530f, 28.079f), new Vector2(23.208f, 27.964f), new Vector2(22.679f, 27.634f),
                    new Vector2(22.379f, 27.769f), new Vector2(22.002f, 28.233f), new Vector2(21.733f, 28.306f), new Vector2(21.808f, 27.873f),
                    new Vector2(21.455f, 27.746f), new Vector2(21.286f, 26.972f), new Vector2(21.513f, 26.668f), new Vector2(21.321f, 26.292f),
                    new Vector2(21.347f, 26.009f), new Vector2(21.628f, 26.222f), new Vector2(21.942f, 26.175f), new Vector2(22.307f, 25.837f),
                    new Vector2(22.419f, 25.996f), new Vector2(22.728f, 25.964f), new Vector2(22.868f, 25.559f), new Vector2(23.350f, 25.686f),
                    new Vector2(23.636f, 25.517f),
                },
                new Vector2[]
                {
                    new Vector2(26.495f, 33.856f), new Vector2(26.989f, 33.770f), new Vector2(26.755f, 34.557f), new Vector2(26.851f, 34.866f),
                    new Vector2(26.715f, 35.379f), new Vector2(26.217f, 35.003f), new Vector2(25.887f, 34.895f), new Vector2(24.981f, 34.387f),
                    new Vector2(25.070f, 33.873f), new Vector2(25.831f, 33.964f),
                },
                new Vector2[]
                {
                    new Vector2(22.562f, 31.100f), new Vector2(22.887f, 30.791f), new Vector2(23.275f, 31.500f), new Vector2(23.184f, 32.823f),
                    new Vector2(22.889f, 32.759f), new Vector2(22.625f, 33.093f), new Vector2(22.379f, 32.829f), new Vector2(22.353f, 31.622f),
                    new Vector2(22.204f, 31.050f),
                },
            },
            new Vector2[][] // KAZ
            {
                new Vector2[]
                {
                    new Vector2(53.950f, 26.759f), new Vector2(53.253f, 27.004f), new Vector2(53.279f, 30.691f), new Vector2(52.947f, 30.740f),
                    new Vector2(52.491f, 29.956f), new Vector2(52.051f, 29.675f), new Vector2(51.314f, 29.883f), new Vector2(51.026f, 30.217f),
                    new Vector2(50.991f, 29.973f), new Vector2(51.150f, 29.557f), new Vector2(51.026f, 29.208f), new Vector2(50.272f, 28.866f),
                    new Vector2(49.980f, 27.969f), new Vector2(49.619f, 27.715f), new Vector2(49.598f, 27.390f), new Vector2(50.230f, 27.485f),
                    new Vector2(50.256f, 26.754f), new Vector2(50.808f, 26.591f), new Vector2(51.377f, 26.740f), new Vector2(51.494f, 25.765f),
                    new Vector2(51.377f, 25.148f), new Vector2(50.726f, 25.195f), new Vector2(50.174f, 24.951f), new Vector2(49.423f, 25.391f),
                    new Vector2(48.817f, 25.601f), new Vector2(48.484f, 25.439f), new Vector2(48.552f, 24.924f), new Vector2(48.138f, 24.256f),
                    new Vector2(47.654f, 24.285f), new Vector2(47.104f, 23.606f), new Vector2(47.478f, 22.848f), new Vector2(47.289f, 22.644f),
                    new Vector2(47.808f, 21.546f), new Vector2(48.475f, 22.125f), new Vector2(48.557f, 21.395f), new Vector2(49.898f, 20.307f),
                    new Vector2(50.913f, 20.282f), new Vector2(52.346f, 20.974f), new Vector2(53.115f, 21.378f), new Vector2(53.806f, 20.957f),
                    new Vector2(53.950f, 20.954f),
                },
            },
            new Vector2[][] // KOS
            {
                new Vector2[]
                {
                    new Vector2(30.284f, 30.144f), new Vector2(30.239f, 29.782f), new Vector2(30.085f, 29.680f), new Vector2(29.947f, 29.411f),
                    new Vector2(30.068f, 29.188f), new Vector2(30.223f, 29.115f), new Vector2(30.312f, 28.783f), new Vector2(30.429f, 28.727f),
                    new Vector2(30.522f, 28.870f), new Vector2(30.644f, 28.931f), new Vector2(30.728f, 29.090f), new Vector2(30.836f, 29.137f),
                    new Vector2(30.962f, 29.323f), new Vector2(31.054f, 29.316f), new Vector2(30.981f, 29.560f), new Vector2(30.904f, 29.680f),
                    new Vector2(30.925f, 29.755f), new Vector2(30.780f, 29.794f), new Vector2(30.396f, 29.948f), new Vector2(30.366f, 30.153f),
                },
            },
            new Vector2[][] // LVA
            {
                new Vector2[]
                {
                    new Vector2(34.636f, 14.525f), new Vector2(34.950f, 14.755f), new Vector2(35.006f, 15.241f), new Vector2(35.214f, 15.830f),
                    new Vector2(34.517f, 16.216f), new Vector2(34.121f, 16.385f), new Vector2(33.497f, 15.900f), new Vector2(33.150f, 15.835f),
                    new Vector2(33.059f, 15.627f), new Vector2(32.420f, 15.727f), new Vector2(31.330f, 15.663f), new Vector2(30.586f, 15.969f),
                    new Vector2(30.609f, 15.216f), new Vector2(30.927f, 14.588f), new Vector2(31.540f, 14.246f), new Vector2(32.058f, 14.994f),
                    new Vector2(32.579f, 14.974f), new Vector2(32.703f, 14.207f), new Vector2(33.258f, 14.029f), new Vector2(33.541f, 14.153f),
                    new Vector2(34.100f, 14.524f),
                },
            },
            System.Array.Empty<Vector2[]>(), // LIE
            new Vector2[][] // LTU
            {
                new Vector2[]
                {
                    new Vector2(34.121f, 16.385f), new Vector2(34.182f, 16.832f), new Vector2(33.649f, 17.154f), new Vector2(33.499f, 17.717f),
                    new Vector2(32.792f, 18.095f), new Vector2(32.165f, 18.088f), new Vector2(32.008f, 17.780f), new Vector2(31.676f, 17.672f),
                    new Vector2(31.622f, 17.418f), new Vector2(31.692f, 17.144f), new Vector2(31.405f, 16.984f), new Vector2(30.724f, 16.810f),
                    new Vector2(30.586f, 15.969f), new Vector2(31.330f, 15.663f), new Vector2(32.420f, 15.727f), new Vector2(33.059f, 15.627f),
                    new Vector2(33.150f, 15.835f), new Vector2(33.497f, 15.900f),
                },
            },
            new Vector2[][] // LUX
            {
                new Vector2[]
                {
                    new Vector2(20.828f, 21.873f), new Vector2(20.959f, 22.098f), new Vector2(20.921f, 22.536f), new Vector2(20.734f, 22.558f),
                    new Vector2(20.589f, 22.470f), new Vector2(20.659f, 21.910f),
                },
            },
            new Vector2[][] // MKD
            {
                new Vector2[]
                {
                    new Vector2(31.447f, 29.680f), new Vector2(31.772f, 30.000f), new Vector2(31.819f, 30.662f), new Vector2(31.695f, 30.696f),
                    new Vector2(31.587f, 30.870f), new Vector2(31.236f, 30.850f), new Vector2(30.988f, 31.068f), new Vector2(30.562f, 31.158f),
                    new Vector2(30.293f, 30.914f), new Vector2(30.202f, 30.484f), new Vector2(30.284f, 30.144f), new Vector2(30.366f, 30.153f),
                    new Vector2(30.396f, 29.948f), new Vector2(30.780f, 29.794f), new Vector2(30.925f, 29.755f), new Vector2(31.147f, 29.696f),
                },
            },
            System.Array.Empty<Vector2[]>(), // MLT
            new Vector2[][] // MDA
            {
                new Vector2[]
                {
                    new Vector2(34.203f, 23.778f), new Vector2(34.358f, 23.631f), new Vector2(34.791f, 23.533f), new Vector2(35.268f, 23.844f),
                    new Vector2(35.537f, 23.882f), new Vector2(35.830f, 24.151f), new Vector2(35.783f, 24.489f), new Vector2(36.019f, 24.653f),
                    new Vector2(36.113f, 25.072f), new Vector2(36.340f, 25.325f), new Vector2(36.295f, 25.474f), new Vector2(36.417f, 25.576f),
                    new Vector2(36.244f, 25.650f), new Vector2(35.860f, 25.620f), new Vector2(35.797f, 25.483f), new Vector2(35.661f, 25.562f),
                    new Vector2(35.708f, 25.742f), new Vector2(35.530f, 26.060f), new Vector2(35.415f, 26.404f), new Vector2(35.252f, 26.512f),
                    new Vector2(35.135f, 26.055f), new Vector2(35.205f, 25.628f), new Vector2(35.184f, 25.190f), new Vector2(34.809f, 24.594f),
                    new Vector2(34.601f, 24.173f), new Vector2(34.400f, 23.877f),
                },
            },
            System.Array.Empty<Vector2[]>(), // MCO
            new Vector2[][] // MNE
            {
                new Vector2[]
                {
                    new Vector2(29.947f, 29.411f), new Vector2(29.771f, 29.499f), new Vector2(29.729f, 29.311f), new Vector2(29.448f, 29.804f),
                    new Vector2(29.490f, 30.122f), new Vector2(29.355f, 30.044f), new Vector2(29.172f, 29.719f), new Vector2(28.891f, 29.520f),
                    new Vector2(28.964f, 29.350f), new Vector2(29.060f, 28.800f), new Vector2(29.271f, 28.567f), new Vector2(29.392f, 28.477f),
                    new Vector2(29.565f, 28.648f), new Vector2(29.659f, 28.787f), new Vector2(29.872f, 28.893f), new Vector2(30.120f, 29.102f),
                    new Vector2(30.068f, 29.188f),
                },
            },
            new Vector2[][] // NOR
            {
                new Vector2[]
                {
                    new Vector2(37.117f, 2.442f), new Vector2(36.010f, 2.843f), new Vector2(35.486f, 2.935f), new Vector2(35.759f, 2.234f),
                    new Vector2(34.926f, 1.836f), new Vector2(33.918f, 2.175f), new Vector2(33.597f, 2.907f), new Vector2(32.977f, 3.351f),
                    new Vector2(32.280f, 3.109f), new Vector2(31.433f, 3.158f), new Vector2(30.710f, 2.630f), new Vector2(30.319f, 2.894f),
                    new Vector2(29.916f, 2.935f), new Vector2(29.820f, 3.593f), new Vector2(28.597f, 3.432f), new Vector2(28.423f, 3.989f),
                    new Vector2(27.799f, 3.986f), new Vector2(27.370f, 4.698f), new Vector2(26.720f, 5.807f), new Vector2(25.711f, 7.213f),
                    new Vector2(25.948f, 7.555f), new Vector2(25.721f, 7.951f), new Vector2(25.077f, 7.934f), new Vector2(24.656f, 8.872f),
                    new Vector2(24.696f, 10.199f), new Vector2(25.110f, 10.707f), new Vector2(24.895f, 11.881f), new Vector2(24.354f, 12.567f),
                    new Vector2(24.069f, 13.144f), new Vector2(23.631f, 12.530f), new Vector2(22.349f, 13.687f), new Vector2(21.481f, 13.921f),
                    new Vector2(20.582f, 13.412f), new Vector2(20.350f, 12.337f), new Vector2(20.144f, 10.030f), new Vector2(20.743f, 9.385f),
                    new Vector2(22.459f, 8.545f), new Vector2(23.743f, 7.515f), new Vector2(24.932f, 6.120f), new Vector2(26.495f, 4.189f),
                    new Vector2(27.583f, 3.437f), new Vector2(29.369f, 2.183f), new Vector2(30.796f, 1.745f), new Vector2(31.866f, 1.797f),
                    new Vector2(32.855f, 0.970f), new Vector2(34.040f, 1.014f), new Vector2(35.207f, 0.814f), new Vector2(37.241f, 1.547f),
                    new Vector2(36.403f, 1.814f),
                },
            },
            new Vector2[][] // NLD
            {
                new Vector2[]
                {
                    new Vector2(21.389f, 18.518f), new Vector2(21.509f, 18.856f), new Vector2(21.347f, 19.772f), new Vector2(21.183f, 20.148f),
                    new Vector2(20.793f, 20.148f), new Vector2(20.903f, 21.196f), new Vector2(20.545f, 20.962f), new Vector2(20.133f, 20.525f),
                    new Vector2(19.531f, 20.734f), new Vector2(19.054f, 20.654f), new Vector2(19.389f, 20.380f), new Vector2(19.960f, 18.909f),
                    new Vector2(20.849f, 18.489f),
                },
            },
            new Vector2[][] // POL
            {
                new Vector2[]
                {
                    new Vector2(32.165f, 18.088f), new Vector2(32.193f, 18.530f), new Vector2(32.373f, 18.911f), new Vector2(32.369f, 19.308f),
                    new Vector2(31.980f, 19.513f), new Vector2(32.179f, 19.977f), new Vector2(32.193f, 20.422f), new Vector2(32.518f, 21.294f),
                    new Vector2(32.451f, 21.575f), new Vector2(32.128f, 21.692f), new Vector2(31.538f, 22.523f), new Vector2(31.704f, 22.973f),
                    new Vector2(31.564f, 22.914f), new Vector2(30.946f, 22.529f), new Vector2(30.478f, 22.671f), new Vector2(30.171f, 22.568f),
                    new Vector2(29.785f, 22.783f), new Vector2(29.458f, 22.428f), new Vector2(29.191f, 22.565f), new Vector2(29.154f, 22.504f),
                    new Vector2(28.856f, 22.011f), new Vector2(28.372f, 21.950f), new Vector2(28.311f, 21.637f), new Vector2(27.864f, 21.526f),
                    new Vector2(27.768f, 21.785f), new Vector2(27.415f, 21.578f), new Vector2(27.455f, 21.302f), new Vector2(26.970f, 21.216f),
                    new Vector2(26.661f, 20.893f), new Vector2(26.395f, 20.255f), new Vector2(26.446f, 19.909f), new Vector2(26.285f, 19.374f),
                    new Vector2(26.048f, 19.019f), new Vector2(26.229f, 18.752f), new Vector2(26.079f, 18.244f), new Vector2(26.521f, 17.949f),
                    new Vector2(27.537f, 17.487f), new Vector2(28.356f, 17.149f), new Vector2(29.004f, 17.318f), new Vector2(29.053f, 17.562f),
                    new Vector2(29.680f, 17.574f), new Vector2(30.480f, 17.687f), new Vector2(31.676f, 17.672f), new Vector2(32.008f, 17.780f),
                },
            },
            new Vector2[][] // PRT
            {
                new Vector2[]
                {
                    new Vector2(11.028f, 30.119f), new Vector2(11.264f, 29.865f), new Vector2(11.528f, 29.719f), new Vector2(11.692f, 30.208f),
                    new Vector2(12.076f, 30.208f), new Vector2(12.186f, 30.082f), new Vector2(12.565f, 30.117f), new Vector2(12.748f, 30.618f),
                    new Vector2(12.446f, 30.889f), new Vector2(12.439f, 31.669f), new Vector2(12.333f, 31.815f), new Vector2(12.308f, 32.289f),
                    new Vector2(12.027f, 32.370f), new Vector2(12.287f, 32.971f), new Vector2(12.106f, 33.627f), new Vector2(12.331f, 33.924f),
                    new Vector2(12.242f, 34.196f), new Vector2(12.001f, 34.572f), new Vector2(12.055f, 34.902f), new Vector2(11.793f, 35.161f),
                    new Vector2(11.451f, 35.020f), new Vector2(11.117f, 35.130f), new Vector2(11.215f, 34.348f), new Vector2(11.154f, 33.734f),
                    new Vector2(10.864f, 33.641f), new Vector2(10.707f, 33.262f), new Vector2(10.759f, 32.609f), new Vector2(11.018f, 32.245f),
                    new Vector2(11.065f, 31.840f), new Vector2(11.201f, 31.239f), new Vector2(11.187f, 30.816f), new Vector2(11.056f, 30.457f),
                },
            },
            new Vector2[][] // GBR
            {
                new Vector2[]
                {
                    new Vector2(12.872f, 18.132f), new Vector2(12.380f, 17.926f), new Vector2(11.978f, 17.941f), new Vector2(12.111f, 17.404f),
                    new Vector2(11.978f, 16.868f), new Vector2(12.523f, 16.827f), new Vector2(13.220f, 17.445f),
                },
                new Vector2[]
                {
                    new Vector2(14.889f, 18.596f), new Vector2(14.891f, 18.596f), new Vector2(14.985f, 18.015f), new Vector2(14.549f, 17.399f),
                    new Vector2(14.540f, 17.386f), new Vector2(13.751f, 17.210f), new Vector2(13.597f, 16.939f), new Vector2(13.833f, 16.492f),
                    new Vector2(13.618f, 16.216f), new Vector2(13.269f, 16.688f), new Vector2(13.230f, 15.725f), new Vector2(12.902f, 15.216f),
                    new Vector2(13.138f, 14.182f), new Vector2(13.644f, 13.369f), new Vector2(14.163f, 13.449f), new Vector2(14.947f, 13.366f),
                    new Vector2(14.252f, 14.447f), new Vector2(14.914f, 14.310f), new Vector2(15.626f, 14.315f), new Vector2(15.457f, 15.129f),
                    new Vector2(14.872f, 16.027f), new Vector2(15.544f, 16.091f), new Vector2(15.595f, 16.196f), new Vector2(16.176f, 17.375f),
                    new Vector2(16.620f, 17.536f), new Vector2(17.021f, 18.675f), new Vector2(17.205f, 19.070f), new Vector2(17.994f, 19.261f),
                    new Vector2(17.914f, 19.901f), new Vector2(17.582f, 20.194f), new Vector2(17.842f, 20.710f), new Vector2(17.257f, 21.235f),
                    new Vector2(16.389f, 21.224f), new Vector2(15.282f, 21.500f), new Vector2(14.978f, 21.304f), new Vector2(14.549f, 21.771f),
                    new Vector2(13.948f, 21.658f), new Vector2(13.492f, 22.040f), new Vector2(13.145f, 21.840f), new Vector2(14.098f, 20.789f),
                    new Vector2(14.680f, 20.574f), new Vector2(14.676f, 20.573f), new Vector2(13.660f, 20.407f), new Vector2(13.475f, 20.009f),
                    new Vector2(14.156f, 19.699f), new Vector2(13.801f, 19.159f), new Vector2(13.922f, 18.504f),
                },
            },
            new Vector2[][] // ROU
            {
                new Vector2[]
                {
                    new Vector2(35.252f, 26.512f), new Vector2(35.542f, 26.696f), new Vector2(35.848f, 26.536f), new Vector2(36.143f, 26.707f),
                    new Vector2(36.157f, 26.964f), new Vector2(35.841f, 27.180f), new Vector2(35.645f, 27.086f), new Vector2(35.462f, 28.292f),
                    new Vector2(35.081f, 28.188f), new Vector2(34.608f, 27.824f), new Vector2(33.843f, 28.057f), new Vector2(33.520f, 28.311f),
                    new Vector2(32.565f, 28.259f), new Vector2(32.067f, 28.103f), new Vector2(31.814f, 28.176f), new Vector2(31.627f, 27.764f),
                    new Vector2(31.508f, 27.590f), new Vector2(31.660f, 27.423f), new Vector2(31.498f, 27.297f), new Vector2(31.295f, 27.522f),
                    new Vector2(30.916f, 27.231f), new Vector2(30.864f, 26.818f), new Vector2(30.469f, 26.583f), new Vector2(30.396f, 26.265f),
                    new Vector2(30.043f, 25.872f), new Vector2(30.565f, 25.684f), new Vector2(30.958f, 25.006f), new Vector2(31.264f, 24.327f),
                    new Vector2(31.662f, 24.119f), new Vector2(31.943f, 23.904f), new Vector2(32.345f, 24.014f), new Vector2(32.762f, 24.019f),
                    new Vector2(33.064f, 24.263f), new Vector2(33.286f, 24.108f), new Vector2(33.766f, 24.014f), new Vector2(33.927f, 23.778f),
                    new Vector2(34.203f, 23.778f), new Vector2(34.400f, 23.877f), new Vector2(34.601f, 24.173f), new Vector2(34.809f, 24.594f),
                    new Vector2(35.184f, 25.190f), new Vector2(35.205f, 25.628f), new Vector2(35.135f, 26.055f),
                },
            },
            new Vector2[][] // RUS
            {
                new Vector2[]
                {
                    new Vector2(31.676f, 17.672f), new Vector2(30.480f, 17.687f), new Vector2(29.680f, 17.574f), new Vector2(29.827f, 17.133f),
                    new Vector2(30.724f, 16.810f), new Vector2(31.405f, 16.984f), new Vector2(31.692f, 17.144f), new Vector2(31.622f, 17.418f),
                },
                new Vector2[]
                {
                    new Vector2(52.982f, 0.000f), new Vector2(53.055f, 0.460f), new Vector2(53.950f, 1.050f), new Vector2(53.950f, 1.359f),
                    new Vector2(53.913f, 1.367f), new Vector2(51.791f, 1.237f), new Vector2(51.618f, 0.793f), new Vector2(50.441f, 0.526f),
                    new Vector2(50.350f, 0.000f),
                },
                new Vector2[]
                {
                    new Vector2(53.950f, 20.954f), new Vector2(53.806f, 20.957f), new Vector2(53.115f, 21.378f), new Vector2(52.346f, 20.974f),
                    new Vector2(50.913f, 20.282f), new Vector2(49.898f, 20.307f), new Vector2(48.557f, 21.395f), new Vector2(48.475f, 22.125f),
                    new Vector2(47.808f, 21.546f), new Vector2(47.289f, 22.644f), new Vector2(47.478f, 22.848f), new Vector2(47.104f, 23.606f),
                    new Vector2(47.654f, 24.285f), new Vector2(48.138f, 24.256f), new Vector2(48.552f, 24.924f), new Vector2(48.484f, 25.439f),
                    new Vector2(48.817f, 25.601f), new Vector2(48.520f, 26.194f), new Vector2(47.890f, 26.358f), new Vector2(47.244f, 27.390f),
                    new Vector2(47.834f, 28.340f), new Vector2(47.771f, 29.014f), new Vector2(48.480f, 30.192f), new Vector2(48.091f, 30.594f),
                    new Vector2(47.979f, 30.848f), new Vector2(47.694f, 30.781f), new Vector2(47.247f, 30.173f), new Vector2(47.064f, 30.139f),
                    new Vector2(46.655f, 29.907f), new Vector2(46.456f, 29.498f), new Vector2(45.850f, 29.288f), new Vector2(45.454f, 29.445f),
                    new Vector2(45.342f, 29.259f), new Vector2(44.457f, 28.780f), new Vector2(43.500f, 28.617f), new Vector2(42.950f, 28.447f),
                    new Vector2(42.871f, 28.565f), new Vector2(42.042f, 27.720f), new Vector2(41.301f, 27.343f), new Vector2(40.739f, 26.756f),
                    new Vector2(41.212f, 26.595f), new Vector2(41.752f, 25.759f), new Vector2(41.387f, 25.363f), new Vector2(42.347f, 24.955f),
                    new Vector2(42.328f, 24.736f), new Vector2(41.745f, 24.897f), new Vector2(41.766f, 24.454f), new Vector2(42.101f, 24.174f),
                    new Vector2(42.730f, 24.102f), new Vector2(42.833f, 23.768f), new Vector2(42.688f, 23.216f), new Vector2(42.953f, 22.692f),
                    new Vector2(42.946f, 22.399f), new Vector2(41.986f, 22.074f), new Vector2(41.607f, 22.084f), new Vector2(41.205f, 21.615f),
                    new Vector2(40.706f, 21.774f), new Vector2(39.883f, 21.422f), new Vector2(39.897f, 21.226f), new Vector2(39.665f, 20.793f),
                    new Vector2(39.145f, 20.744f), new Vector2(39.092f, 20.434f), new Vector2(39.255f, 20.231f), new Vector2(38.839f, 19.666f),
                    new Vector2(38.165f, 19.762f), new Vector2(37.968f, 19.711f), new Vector2(37.805f, 19.938f), new Vector2(37.561f, 19.899f),
                    new Vector2(37.402f, 19.258f), new Vector2(37.248f, 18.926f), new Vector2(37.374f, 18.833f), new Vector2(37.898f, 18.867f),
                    new Vector2(38.151f, 18.648f), new Vector2(37.964f, 18.383f), new Vector2(37.526f, 18.207f), new Vector2(37.564f, 18.025f),
                    new Vector2(37.299f, 17.843f), new Vector2(36.892f, 17.188f), new Vector2(37.032f, 16.918f), new Vector2(36.969f, 16.450f),
                    new Vector2(36.333f, 16.211f), new Vector2(35.991f, 16.329f), new Vector2(35.900f, 16.082f), new Vector2(35.214f, 15.830f),
                    new Vector2(35.006f, 15.241f), new Vector2(34.950f, 14.755f), new Vector2(34.636f, 14.525f), new Vector2(34.917f, 14.209f),
                    new Vector2(34.723f, 13.276f), new Vector2(35.186f, 12.699f), new Vector2(35.088f, 12.525f), new Vector2(35.827f, 11.971f),
                    new Vector2(35.146f, 11.497f), new Vector2(36.536f, 10.219f), new Vector2(37.140f, 9.642f), new Vector2(37.386f, 9.133f),
                    new Vector2(36.424f, 8.447f), new Vector2(36.688f, 7.796f), new Vector2(36.103f, 7.051f), new Vector2(36.541f, 6.194f),
                    new Vector2(35.785f, 5.055f), new Vector2(36.384f, 4.302f), new Vector2(35.390f, 3.635f), new Vector2(35.486f, 2.935f),
                    new Vector2(36.010f, 2.843f), new Vector2(37.117f, 2.442f), new Vector2(37.786f, 2.093f), new Vector2(38.853f, 2.699f),
                    new Vector2(40.634f, 2.936f), new Vector2(43.091f, 4.067f), new Vector2(43.589f, 4.543f), new Vector2(43.631f, 5.208f),
                    new Vector2(42.911f, 5.734f), new Vector2(41.848f, 6.000f), new Vector2(38.947f, 5.240f), new Vector2(38.469f, 5.367f),
                    new Vector2(39.529f, 6.100f), new Vector2(39.571f, 6.563f), new Vector2(39.613f, 7.586f), new Vector2(40.451f, 7.890f),
                    new Vector2(40.959f, 8.149f), new Vector2(41.043f, 7.665f), new Vector2(40.650f, 7.235f), new Vector2(41.064f, 6.856f),
                    new Vector2(42.637f, 7.479f), new Vector2(43.182f, 7.235f), new Vector2(42.747f, 6.502f), new Vector2(44.261f, 5.524f),
                    new Vector2(44.860f, 5.582f), new Vector2(45.468f, 5.930f), new Vector2(45.845f, 5.243f), new Vector2(45.304f, 4.647f),
                    new Vector2(45.623f, 4.050f), new Vector2(45.145f, 3.429f), new Vector2(46.963f, 3.750f), new Vector2(47.333f, 4.311f),
                    new Vector2(46.512f, 4.434f), new Vector2(46.514f, 4.989f), new Vector2(47.027f, 5.333f), new Vector2(48.031f, 5.116f),
                    new Vector2(48.190f, 4.478f), new Vector2(49.547f, 4.001f), new Vector2(51.817f, 3.143f), new Vector2(52.306f, 3.192f),
                    new Vector2(51.667f, 3.799f), new Vector2(52.472f, 3.903f), new Vector2(52.938f, 3.561f), new Vector2(53.950f, 3.538f),
                },
                new Vector2[]
                {
                    new Vector2(38.633f, 26.028f), new Vector2(38.804f, 25.781f), new Vector2(39.267f, 25.996f), new Vector2(39.475f, 26.035f),
                    new Vector2(39.560f, 26.233f), new Vector2(39.658f, 26.263f), new Vector2(39.663f, 26.349f), new Vector2(39.981f, 26.590f),
                    new Vector2(40.645f, 26.531f), new Vector2(40.517f, 26.886f), new Vector2(39.805f, 27.060f), new Vector2(38.923f, 27.639f),
                    new Vector2(38.563f, 27.434f), new Vector2(38.706f, 26.966f), new Vector2(37.994f, 26.673f), new Vector2(38.111f, 26.481f),
                    new Vector2(38.731f, 26.148f),
                },
            },
            System.Array.Empty<Vector2[]>(), // SMR
            new Vector2[][] // SRB
            {
                new Vector2[]
                {
                    new Vector2(29.139f, 26.090f), new Vector2(29.638f, 25.828f), new Vector2(30.043f, 25.872f), new Vector2(30.396f, 26.265f),
                    new Vector2(30.469f, 26.583f), new Vector2(30.864f, 26.818f), new Vector2(30.916f, 27.231f), new Vector2(31.295f, 27.522f),
                    new Vector2(31.498f, 27.297f), new Vector2(31.660f, 27.423f), new Vector2(31.508f, 27.590f), new Vector2(31.627f, 27.764f),
                    new Vector2(31.468f, 27.991f), new Vector2(31.524f, 28.357f), new Vector2(31.840f, 28.788f), new Vector2(31.594f, 29.102f),
                    new Vector2(31.484f, 29.420f), new Vector2(31.554f, 29.538f), new Vector2(31.447f, 29.680f), new Vector2(31.147f, 29.696f),
                    new Vector2(30.925f, 29.755f), new Vector2(30.904f, 29.680f), new Vector2(30.981f, 29.560f), new Vector2(31.054f, 29.316f),
                    new Vector2(30.962f, 29.323f), new Vector2(30.836f, 29.137f), new Vector2(30.728f, 29.090f), new Vector2(30.644f, 28.931f),
                    new Vector2(30.522f, 28.870f), new Vector2(30.429f, 28.727f), new Vector2(30.312f, 28.783f), new Vector2(30.223f, 29.115f),
                    new Vector2(30.068f, 29.188f), new Vector2(30.120f, 29.102f), new Vector2(29.872f, 28.893f), new Vector2(29.659f, 28.787f),
                    new Vector2(29.565f, 28.648f), new Vector2(29.392f, 28.477f), new Vector2(29.544f, 28.431f), new Vector2(29.640f, 27.961f),
                    new Vector2(29.327f, 27.577f), new Vector2(29.488f, 27.136f), new Vector2(29.254f, 27.140f), new Vector2(29.505f, 26.764f),
                    new Vector2(29.296f, 26.478f),
                },
            },
            new Vector2[][] // SWE
            {
                new Vector2[]
                {
                    new Vector2(24.069f, 13.144f), new Vector2(24.354f, 12.567f), new Vector2(24.895f, 11.881f), new Vector2(25.110f, 10.707f),
                    new Vector2(24.696f, 10.199f), new Vector2(24.656f, 8.872f), new Vector2(25.077f, 7.934f), new Vector2(25.721f, 7.951f),
                    new Vector2(25.948f, 7.555f), new Vector2(25.711f, 7.213f), new Vector2(26.720f, 5.807f), new Vector2(27.370f, 4.698f),
                    new Vector2(27.799f, 3.986f), new Vector2(28.423f, 3.989f), new Vector2(28.597f, 3.432f), new Vector2(29.820f, 3.593f),
                    new Vector2(29.916f, 2.935f), new Vector2(30.319f, 2.894f), new Vector2(31.187f, 3.383f), new Vector2(32.200f, 4.064f),
                    new Vector2(32.219f, 5.604f), new Vector2(32.437f, 5.993f), new Vector2(31.318f, 6.276f), new Vector2(30.689f, 6.975f),
                    new Vector2(30.789f, 7.586f), new Vector2(29.757f, 8.390f), new Vector2(28.501f, 9.251f), new Vector2(28.028f, 10.659f),
                    new Vector2(28.491f, 11.364f), new Vector2(29.111f, 11.919f), new Vector2(28.515f, 13.046f), new Vector2(27.838f, 13.279f),
                    new Vector2(27.590f, 14.959f), new Vector2(27.223f, 15.896f), new Vector2(26.434f, 15.800f), new Vector2(26.065f, 16.592f),
                    new Vector2(25.314f, 16.638f), new Vector2(25.105f, 15.693f), new Vector2(24.562f, 14.557f),
                },
            },
            new Vector2[][] // CHE
            {
                new Vector2[]
                {
                    new Vector2(23.137f, 24.476f), new Vector2(23.161f, 24.652f), new Vector2(23.062f, 24.897f), new Vector2(23.355f, 25.080f),
                    new Vector2(23.687f, 25.107f), new Vector2(23.636f, 25.517f), new Vector2(23.350f, 25.686f), new Vector2(22.868f, 25.559f),
                    new Vector2(22.728f, 25.964f), new Vector2(22.419f, 25.996f), new Vector2(22.307f, 25.837f), new Vector2(21.942f, 26.175f),
                    new Vector2(21.628f, 26.222f), new Vector2(21.347f, 26.009f), new Vector2(21.125f, 25.571f), new Vector2(20.814f, 25.727f),
                    new Vector2(20.825f, 25.275f), new Vector2(21.300f, 24.713f), new Vector2(21.279f, 24.459f), new Vector2(21.574f, 24.550f),
                    new Vector2(21.754f, 24.379f), new Vector2(22.307f, 24.386f), new Vector2(22.440f, 24.169f),
                },
            },
            new Vector2[][] // TUR
            {
                new Vector2[]
                {
                    new Vector2(46.002f, 34.829f), new Vector2(45.690f, 34.998f), new Vector2(45.463f, 34.745f), new Vector2(44.705f, 34.614f),
                    new Vector2(44.427f, 34.770f), new Vector2(43.687f, 34.926f), new Vector2(43.339f, 34.909f), new Vector2(42.590f, 35.284f),
                    new Vector2(42.054f, 35.288f), new Vector2(41.710f, 35.098f), new Vector2(40.994f, 35.378f), new Vector2(40.781f, 35.183f),
                    new Vector2(40.746f, 35.740f), new Vector2(40.571f, 35.960f), new Vector2(40.397f, 36.178f), new Vector2(40.159f, 35.725f),
                    new Vector2(40.404f, 35.349f), new Vector2(40.009f, 35.435f), new Vector2(39.464f, 35.205f), new Vector2(39.017f, 35.780f),
                    new Vector2(38.032f, 35.892f), new Vector2(37.505f, 35.356f), new Vector2(36.803f, 35.322f), new Vector2(36.653f, 35.736f),
                    new Vector2(36.204f, 35.855f), new Vector2(35.577f, 35.323f), new Vector2(34.868f, 35.342f), new Vector2(34.482f, 34.347f),
                    new Vector2(34.007f, 33.792f), new Vector2(34.323f, 33.015f), new Vector2(33.911f, 32.536f), new Vector2(34.632f, 31.579f),
                    new Vector2(35.633f, 31.541f), new Vector2(35.907f, 30.781f), new Vector2(37.145f, 30.913f), new Vector2(37.926f, 30.264f),
                    new Vector2(38.684f, 29.982f), new Vector2(39.759f, 29.960f), new Vector2(40.893f, 30.665f), new Vector2(41.827f, 31.051f),
                    new Vector2(42.583f, 30.897f), new Vector2(43.142f, 30.987f), new Vector2(43.910f, 30.464f), new Vector2(44.602f, 30.417f),
                    new Vector2(45.229f, 30.907f), new Vector2(45.339f, 31.260f), new Vector2(45.276f, 31.747f), new Vector2(45.761f, 31.996f),
                    new Vector2(46.016f, 32.287f), new Vector2(45.571f, 32.571f), new Vector2(45.775f, 33.719f), new Vector2(45.646f, 34.029f),
                },
                new Vector2[]
                {
                    new Vector2(33.876f, 30.173f), new Vector2(34.538f, 29.858f), new Vector2(35.097f, 29.992f), new Vector2(35.174f, 30.378f),
                    new Vector2(35.743f, 30.699f), new Vector2(35.624f, 30.945f), new Vector2(34.851f, 31.001f), new Vector2(34.575f, 31.309f),
                    new Vector2(34.032f, 31.849f), new Vector2(33.829f, 31.381f), new Vector2(33.836f, 31.177f), new Vector2(33.990f, 31.063f),
                    new Vector2(34.192f, 30.439f),
                },
            },
            new Vector2[][] // UKR
            {
                new Vector2[]
                {
                    new Vector2(37.561f, 19.899f), new Vector2(37.805f, 19.938f), new Vector2(37.968f, 19.711f), new Vector2(38.165f, 19.762f),
                    new Vector2(38.839f, 19.666f), new Vector2(39.255f, 20.231f), new Vector2(39.092f, 20.434f), new Vector2(39.145f, 20.744f),
                    new Vector2(39.665f, 20.793f), new Vector2(39.897f, 21.226f), new Vector2(39.883f, 21.422f), new Vector2(40.706f, 21.774f),
                    new Vector2(41.205f, 21.615f), new Vector2(41.607f, 22.084f), new Vector2(41.986f, 22.074f), new Vector2(42.946f, 22.399f),
                    new Vector2(42.953f, 22.692f), new Vector2(42.688f, 23.216f), new Vector2(42.833f, 23.768f), new Vector2(42.730f, 24.102f),
                    new Vector2(42.101f, 24.174f), new Vector2(41.766f, 24.454f), new Vector2(41.745f, 24.897f), new Vector2(41.226f, 24.978f),
                    new Vector2(40.793f, 25.302f), new Vector2(40.184f, 25.354f), new Vector2(39.625f, 25.727f), new Vector2(39.658f, 26.263f),
                    new Vector2(39.560f, 26.233f), new Vector2(39.475f, 26.035f), new Vector2(39.267f, 25.996f), new Vector2(38.804f, 25.781f),
                    new Vector2(38.633f, 26.028f), new Vector2(38.544f, 25.920f), new Vector2(37.533f, 25.667f), new Vector2(37.489f, 25.293f),
                    new Vector2(36.887f, 25.417f), new Vector2(36.646f, 25.967f), new Vector2(36.143f, 26.707f), new Vector2(35.848f, 26.536f),
                    new Vector2(35.542f, 26.696f), new Vector2(35.252f, 26.512f), new Vector2(35.415f, 26.404f), new Vector2(35.530f, 26.060f),
                    new Vector2(35.708f, 25.742f), new Vector2(35.661f, 25.562f), new Vector2(35.797f, 25.483f), new Vector2(35.860f, 25.620f),
                    new Vector2(36.244f, 25.650f), new Vector2(36.417f, 25.576f), new Vector2(36.295f, 25.474f), new Vector2(36.340f, 25.325f),
                    new Vector2(36.113f, 25.072f), new Vector2(36.019f, 24.653f), new Vector2(35.783f, 24.489f), new Vector2(35.830f, 24.151f),
                    new Vector2(35.537f, 23.882f), new Vector2(35.268f, 23.844f), new Vector2(34.791f, 23.533f), new Vector2(34.358f, 23.631f),
                    new Vector2(34.203f, 23.778f), new Vector2(33.927f, 23.778f), new Vector2(33.766f, 24.014f), new Vector2(33.286f, 24.108f),
                    new Vector2(33.064f, 24.263f), new Vector2(32.762f, 24.019f), new Vector2(32.345f, 24.014f), new Vector2(31.943f, 23.904f),
                    new Vector2(31.662f, 24.119f), new Vector2(31.618f, 23.850f), new Vector2(31.255f, 23.577f), new Vector2(31.384f, 23.174f),
                    new Vector2(31.564f, 22.914f), new Vector2(31.704f, 22.973f), new Vector2(31.538f, 22.523f), new Vector2(32.128f, 21.692f),
                    new Vector2(32.451f, 21.575f), new Vector2(32.518f, 21.294f), new Vector2(32.193f, 20.422f), new Vector2(32.504f, 20.383f),
                    new Vector2(32.860f, 20.112f), new Vector2(33.363f, 20.089f), new Vector2(34.021f, 20.168f), new Vector2(34.746f, 20.407f),
                    new Vector2(35.256f, 20.427f), new Vector2(35.502f, 20.573f), new Vector2(35.745f, 20.398f), new Vector2(35.916f, 20.632f),
                    new Vector2(36.501f, 20.585f), new Vector2(36.761f, 20.681f), new Vector2(36.803f, 20.177f), new Vector2(37.002f, 19.958f),
                },
            },
            System.Array.Empty<Vector2[]>(), // VAT
        };
    }
}
