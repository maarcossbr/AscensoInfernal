
using System.Collections;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

public class EnemBasicoTests
{
    private GameObject enemigo;
    private Rigidbody2D rb;
    private enem_basico enemigoScript;

    [SetUp]
    public void SetUp()
    {
        enemigo = new GameObject("EnemigoBasico");

        rb = enemigo.AddComponent<Rigidbody2D>();
        rb.gravityScale = 0f;

        enemigoScript = enemigo.AddComponent<enem_basico>();

        enemigoScript.velocidad = 2f;
        enemigoScript.distancia = 2f;

        EjecutarMetodoPrivado("Start");

        // Evitar que Unity ejecute FixedUpdate automaticamente.
        enemigoScript.enabled = false;
    }

    [TearDown]
    public void TearDown()
    {
        if (enemigo != null)
            Object.DestroyImmediate(enemigo);
    }

    private void EjecutarMetodoPrivado(string nombre)
    {
        MethodInfo metodo = typeof(enem_basico).GetMethod(
            nombre,
            BindingFlags.NonPublic | BindingFlags.Instance
        );

        Assert.IsNotNull(metodo, "No se encontro el metodo " + nombre);

        metodo.Invoke(enemigoScript, null);
    }

    private bool ObtenerDireccion()
    {
        FieldInfo campo = typeof(enem_basico).GetField(
            "izq",
            BindingFlags.NonPublic | BindingFlags.Instance
        );

        Assert.IsNotNull(campo);

        return (bool)campo.GetValue(enemigoScript);
    }

    private void EstablecerDireccion(bool izquierda)
    {
        FieldInfo campo = typeof(enem_basico).GetField(
            "izq",
            BindingFlags.NonPublic | BindingFlags.Instance
        );

        Assert.IsNotNull(campo);

        campo.SetValue(enemigoScript, izquierda);
    }

    private void EjecutarFixedUpdate()
    {
        EjecutarMetodoPrivado("FixedUpdate");
    }

    [Test]
    public void Start_SavesInitialPosition()
    {
        Assert.AreEqual(0f, rb.position.x, 0.01f);
    }

    [UnityTest]
    public IEnumerator FixedUpdate_MovesToTheLeftInitially()
    {
        Vector2 posicionInicial = rb.position;

        EjecutarFixedUpdate();

        yield return new WaitForFixedUpdate();

        Assert.Less(rb.position.x, posicionInicial.x);
    }

    [UnityTest]
    public IEnumerator FixedUpdate_ChangesDirectionAtLeftLimit()
    {
        rb.position = new Vector2(-2f, 0f);
        EstablecerDireccion(true);

        EjecutarFixedUpdate();

        Assert.IsFalse(ObtenerDireccion());

        yield return new WaitForFixedUpdate();

        Assert.Greater(rb.position.x, -2f);
    }

    [UnityTest]
    public IEnumerator FixedUpdate_MovesToTheRight()
    {
        EstablecerDireccion(false);
        rb.position = Vector2.zero;

        EjecutarFixedUpdate();

        yield return new WaitForFixedUpdate();

        Assert.Greater(rb.position.x, 0f);
    }

    [UnityTest]
    public IEnumerator FixedUpdate_ChangesDirectionAtRightLimit()
    {
        rb.position = new Vector2(2f, 0f);
        EstablecerDireccion(false);

        EjecutarFixedUpdate();

        Assert.IsTrue(ObtenerDireccion());

        yield return new WaitForFixedUpdate();

        Assert.Less(rb.position.x, 2f);
    }

    [Test]
    public void FixedUpdate_WithZeroSpeed_DoesNotMove()
    {
        enemigoScript.velocidad = 0f;

        Vector2 posicionInicial = rb.position;

        EjecutarFixedUpdate();

        Assert.AreEqual(
            posicionInicial.x,
            rb.position.x,
            0.001f
        );
    }
}

