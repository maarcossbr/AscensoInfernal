
using System.Reflection;
using NUnit.Framework;
using UnityEngine;

public class CamaraTests
{
    private GameObject camaraObject;
    private GameObject objetivoObject;

    private Camara camara;
    private Transform objetivo;

    [SetUp]
    public void SetUp()
    {
        // Crear camara
        camaraObject = new GameObject("Camara_Test");
        camaraObject.transform.position = new Vector3(5f, 10f, -7f);

        camara = camaraObject.AddComponent<Camara>();

        // Crear objetivo
        objetivoObject = new GameObject("Objetivo_Test");
        objetivo = objetivoObject.transform;

        // Configurar seguimiento
        ConfigurarCampo("objetivo", objetivo);
        ConfigurarCampo("offsetHorizontal", 0f);
        ConfigurarCampo("offsetVertical", 2f);

        ConfigurarCampo("suavizadoHorizontal", 0f);
        ConfigurarCampo("suavizadoVertical", 0f);

        ConfigurarCampo("maxAltura", 98f);

        // Configurar limites horizontales
        ConfigurarCampo("limitarMovimientoHorizontal", true);
        ConfigurarCampo("limiteIzquierdo", -15f);
        ConfigurarCampo("limiteDerecho", 15f);
    }

    [TearDown]
    public void TearDown()
    {
        if (objetivoObject != null)
            Object.DestroyImmediate(objetivoObject);

        if (camaraObject != null)
            Object.DestroyImmediate(camaraObject);
    }

    // --------------------------------------------------
    // METODOS AUXILIARES
    // --------------------------------------------------

    private void ConfigurarCampo(string nombre, object valor)
    {
        FieldInfo field = typeof(Camara).GetField(
            nombre,
            BindingFlags.NonPublic | BindingFlags.Instance
        );

        Assert.IsNotNull(
            field,
            "No se ha encontrado el campo " + nombre
        );

        field.SetValue(camara, valor);
    }

    private T ObtenerCampo<T>(string nombre)
    {
        FieldInfo field = typeof(Camara).GetField(
            nombre,
            BindingFlags.NonPublic | BindingFlags.Instance
        );

        Assert.IsNotNull(
            field,
            "No se ha encontrado el campo " + nombre
        );

        return (T)field.GetValue(camara);
    }

    private void InvocarMetodo(string nombre)
    {
        MethodInfo method = typeof(Camara).GetMethod(
            nombre,
            BindingFlags.NonPublic | BindingFlags.Instance
        );

        Assert.IsNotNull(
            method,
            "No se ha encontrado el metodo " + nombre
        );

        method.Invoke(camara, null);
    }

    // --------------------------------------------------
    // TESTS DE INICIALIZACION
    // --------------------------------------------------

    [Test]
    public void Awake_GuardaPosicionInicialDeLaCamara()
    {
        Assert.AreEqual(10f, ObtenerCampo<float>("alturaBase"));
        Assert.AreEqual(5f, ObtenerCampo<float>("posicionXBase"));
        Assert.AreEqual(-7f, ObtenerCampo<float>("posicionZBase"));
    }

    // --------------------------------------------------
    // TESTS DE SEGUIMIENTO
    // --------------------------------------------------

    [Test]
    public void ActualizarSeguimiento_SinObjetivo_NoModificaPosicion()
    {
        ConfigurarCampo("objetivo", null);

        ConfigurarCampo("alturaBase", 25f);
        ConfigurarCampo("posicionXBase", 8f);

        InvocarMetodo("ActualizarSeguimiento");

        Assert.AreEqual(
            25f,
            ObtenerCampo<float>("alturaBase")
        );

        Assert.AreEqual(
            8f,
            ObtenerCampo<float>("posicionXBase")
        );
    }

    [Test]
    public void ActualizarSeguimiento_ActualizaPosicionHorizontal()
    {
        objetivo.position = new Vector3(10f, 0f, 0f);

        ConfigurarCampo("offsetHorizontal", 2f);
        ConfigurarCampo("posicionXBase", 0f);

        InvocarMetodo("ActualizarSeguimiento");

        Assert.AreEqual(
            12f,
            ObtenerCampo<float>("posicionXBase"),
            0.01f
        );
    }

    [Test]
    public void ActualizarSeguimiento_AplicaOffsetHorizontal()
    {
        objetivo.position = new Vector3(10f, 0f, 0f);

        ConfigurarCampo("offsetHorizontal", 3f);
        ConfigurarCampo("posicionXBase", 13f);

        InvocarMetodo("ActualizarSeguimiento");

        Assert.AreEqual(
            13f,
            ObtenerCampo<float>("posicionXBase"),
            0.01f
        );
    }

    [Test]
    public void ActualizarSeguimiento_ActualizaPosicionVertical()
    {
        objetivo.position = new Vector3(0f, 12f, 0f);

        ConfigurarCampo("alturaBase", 0f);

        InvocarMetodo("ActualizarSeguimiento");

        Assert.AreEqual(
            14f,
            ObtenerCampo<float>("alturaBase"),
            0.01f
        );
    }

    [Test]
    public void ActualizarSeguimiento_ObjetivoSuperaAlturaMaxima()
    {
        objetivo.position = new Vector3(0f, 150f, 0f);

        ConfigurarCampo("alturaBase", 0f);

        InvocarMetodo("ActualizarSeguimiento");

        Assert.AreEqual(
            100f,
            ObtenerCampo<float>("alturaBase"),
            0.01f
        );
    }

    // --------------------------------------------------
    // TESTS DE LIMITES HORIZONTALES
    // --------------------------------------------------

    [Test]
    public void ActualizarSeguimiento_SuperaLimiteIzquierdo_NoAvanzaMas()
    {
        objetivo.position = new Vector3(-30f, 0f, 0f);

        ConfigurarCampo("posicionXBase", 0f);

        InvocarMetodo("ActualizarSeguimiento");

        Assert.AreEqual(
            -15f,
            ObtenerCampo<float>("posicionXBase"),
            0.01f
        );
    }

    [Test]
    public void ActualizarSeguimiento_SuperaLimiteDerecho_NoAvanzaMas()
    {
        objetivo.position = new Vector3(30f, 0f, 0f);

        ConfigurarCampo("posicionXBase", 0f);

        InvocarMetodo("ActualizarSeguimiento");

        Assert.AreEqual(
            15f,
            ObtenerCampo<float>("posicionXBase"),
            0.01f
        );
    }

    [Test]
    public void ActualizarSeguimiento_LimitesDesactivados_PermiteMovimientoHorizontal()
    {
        ConfigurarCampo("limitarMovimientoHorizontal", false);

        objetivo.position = new Vector3(30f, 0f, 0f);

        ConfigurarCampo("posicionXBase", 0f);

        InvocarMetodo("ActualizarSeguimiento");

        Assert.AreEqual(
            30f,
            ObtenerCampo<float>("posicionXBase"),
            0.01f
        );
    }

    // --------------------------------------------------
    // TESTS DE SACUDIDA
    // --------------------------------------------------

    [Test]
    public void IniciarSacudida_ValoresPositivos_ActivaSacudida()
    {
        camara.IniciarSacudida(0.8f, 2f);

        Assert.AreEqual(
            0.8f,
            ObtenerCampo<float>("intensidadActual")
        );

        Assert.AreEqual(
            2f,
            ObtenerCampo<float>("duracionSacudidaActual")
        );

        Assert.AreEqual(
            2f,
            ObtenerCampo<float>("tiempoRestanteSacudida")
        );
    }

    [Test]
    public void IniciarSacudida_IntensidadCero_NoActivaSacudida()
    {
        camara.IniciarSacudida(0f, 2f);

        Assert.AreEqual(
            0f,
            ObtenerCampo<float>("tiempoRestanteSacudida")
        );
    }

    [Test]
    public void IniciarSacudida_DuracionCero_NoActivaSacudida()
    {
        camara.IniciarSacudida(0.8f, 0f);

        Assert.AreEqual(
            0f,
            ObtenerCampo<float>("tiempoRestanteSacudida")
        );
    }

    [Test]
    public void IniciarSacudida_ValoresNegativos_NoActivaSacudida()
    {
        camara.IniciarSacudida(-1f, -2f);

        Assert.AreEqual(
            0f,
            ObtenerCampo<float>("tiempoRestanteSacudida")
        );
    }

    // --------------------------------------------------
    // TESTS DE ACTUALIZACION DE LA POSICION FINAL
    // --------------------------------------------------

    [Test]
    public void ActualizarSacudida_SinSacudida_MantienePosicionBase()
    {
        ConfigurarCampo("posicionXBase", 12f);
        ConfigurarCampo("alturaBase", 25f);
        ConfigurarCampo("posicionZBase", -7f);

        InvocarMetodo("ActualizarSacudida");

        Assert.AreEqual(
            new Vector3(12f, 25f, -7f),
            camaraObject.transform.position
        );
    }
}
