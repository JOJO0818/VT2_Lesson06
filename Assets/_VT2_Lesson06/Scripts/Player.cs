using UnityEditor;
using UnityEngine;

public class Player
{
    public GameObject Shape {  get; set; }

    public string Name { get; set; }
    public Player(string objectName)
    {
        Debug.Log($"{objectName}Çê∂ê¨ÇµÇ‹Ç∑");

        Name = objectName;
    }
    
    public void Update()
    {
        
    }

    public GameObject CreateShape()
    {
        Shape = GameObject.CreatePrimitive(PrimitiveType.Capsule);

        Shape.name = Name;

        Shape.AddComponent<Rigidbody>();

        return Shape;
    }

    public void Death()
    {
        GameObject.Destroy( Shape );
    } 
}
