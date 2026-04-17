using System;
using UnityEngine;

[RequireComponent(typeof(IPlaygroundSketch))]
public class SketchRuntime : MonoBehaviour {

    private Sketch sketch;
    void Start() {
        if (ValidateSketch() == false) Debug.LogWarning("Ensure there is a Sketch Component on this GameObject");

        //do stuff
        if (sketch != null) sketch.OnStart();

    }

    // Update is called once per frame
    void Update() {

        //do stuff
        if (sketch != null) sketch.OnUpdate();
    }

    void OnValidate() {
        name = "***Sketch Runtime***";
        transform.SetAsFirstSibling();
    }

    /// <summary>
    /// Validates if the sketch is present on the gameObject.
    /// </summary>
    /// <returns></returns>
    bool ValidateSketch() {
        sketch = GetComponent<Sketch>();
        return sketch != null;
    }
}
