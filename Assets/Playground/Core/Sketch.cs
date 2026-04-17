using UnityEngine;

public class Sketch : MonoBehaviour, IPlaygroundSketch {
    public void OnStart() {
        Debug.Log("Hello World!");
    }

    public void OnUpdate() {
    }
}
    //     var circle = CreateCircle(20, 50, 10)
    //         .Fill(255, 0, 0) //set fill
    //         .Stroke(2)
    //         .StrokeWeight(2)
    //         .AddCollider()
    //         .AddRigidBody();
    //     var rigidBody = circle.RigidBody();
    //     rigidBody.isKinematic = true;

    //     var square = CreateSquare (0, 5, 20)
    //         .CopyAppearance (circle) //copy appearance of
    //         .AddPhysicsCollider()
    //         .AddRigidBody();

    //     square.Rigidbody.MakeKinematic(true);


    // // Update is called once per frame
    // public void OnUpdate() {
    // //     circle.Rotate(30 * deltaTime);
    // }
