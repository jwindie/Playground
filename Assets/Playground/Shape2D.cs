using UnityEngine;

public class Shape2D : Shape {
    /// <summary>
    /// The collider attached to the shape.
    /// </summary>
    public Collider2D Collider { get; private set; }
    /// <summary>
    /// The RigidBody attached to the shape.
    /// </summary>
    public Rigidbody2D Rigidbody { get; private set; }

    /// <summary>
    /// Adds a collider to the shape.
    /// </summary>
    /// <param name="newCollider"></param>
    /// <returns></returns>
    // Shape2D AddCollider(Collider newCollider) {
    //     if (newCollider == null) {
    //         Debug.LogWarning (
    //     }
    // }
}