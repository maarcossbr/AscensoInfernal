
using System.Reflection;
using NUnit.Framework;
using UnityEngine;

public class BulletTests
{
    private GameObject bulletObject;
    private Rigidbody2D rb;
    private bullet bulletScript;

    [SetUp]
    public void SetUp()
    {
        bulletObject = new GameObject("BulletTest");

        rb = bulletObject.AddComponent<Rigidbody2D>();
        rb.gravityScale = 0f;

        bulletScript = bulletObject.AddComponent<bullet>();

        bulletScript.velocidad = 5f;
        bulletScript.tiempoDeVida = 4f;
    }

    [TearDown]
    public void TearDown()
    {
        if (bulletObject != null)
            Object.DestroyImmediate(bulletObject);
    }

    private void EjecutarStart()
    {
        MethodInfo metodo = typeof(bullet).GetMethod(
            "Start",
            BindingFlags.NonPublic | BindingFlags.Instance
        );

        Assert.IsNotNull(metodo, "No se encontro el metodo Start.");

        metodo.Invoke(bulletScript, null);
    }

    [Test]
    public void Start_UsesConfiguredSpeed()
    {
        EjecutarStart();

        Assert.AreEqual(5f, rb.linearVelocity.magnitude, 0.01f);
    }

    [Test]
    public void Start_MovesTowardsRight()
    {
        bulletObject.transform.right = Vector3.right;

        EjecutarStart();

        Assert.AreEqual(5f, rb.linearVelocity.x, 0.01f);
        Assert.AreEqual(0f, rb.linearVelocity.y, 0.01f);
    }

    [Test]
    public void Start_MovesTowardsLeft()
    {
        bulletObject.transform.right = Vector3.left;

        EjecutarStart();

        Assert.AreEqual(-5f, rb.linearVelocity.x, 0.01f);
        Assert.AreEqual(0f, rb.linearVelocity.y, 0.01f);
    }

    [Test]
    public void Start_UsesDifferentConfiguredSpeed()
    {
        bulletScript.velocidad = 12f;

        EjecutarStart();

        Assert.AreEqual(12f, rb.linearVelocity.magnitude, 0.01f);
    }

    [Test]
    public void Start_MovesInRotatedDirection()
    {
        bulletObject.transform.rotation =
            Quaternion.Euler(0f, 0f, 90f);

        EjecutarStart();

        Assert.AreEqual(0f, rb.linearVelocity.x, 0.01f);
        Assert.AreEqual(5f, rb.linearVelocity.y, 0.01f);
    }
}
