using UnityEngine;
using System.Collections.Generic;

// Build a solid six-point star with a raised bevel and a flat underside.
[ExecuteAlways, RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
public class StarMesh : MonoBehaviour
{
    Mesh mesh;
    void OnEnable()
    {
        var points = new List<Vector3>();
        var indices = new List<int>();
        Vector3 Rim(int i,float scale,float z)
        {
            float angle = i*Mathf.PI/6;
            float r = (i%2==0 ? .5f : .31f)*scale;
            return new Vector3(Mathf.Sin(angle)*r,Mathf.Cos(angle)*r,z);
        }
        void Face(Vector3 a,Vector3 b,Vector3 c)
        {
            indices.Add(points.Count); points.Add(a);
            indices.Add(points.Count); points.Add(b);
            indices.Add(points.Count); points.Add(c);
        }
        for(int i=0;i<12;i++)
        {
            int j=i+1;
            var a=Rim(i,.83f,-.15f); var b=Rim(j,.83f,-.15f);
            var c=Rim(i,1,-.08f); var d=Rim(j,1,-.08f);
            var e=Rim(i,1,.15f); var f=Rim(j,1,.15f);
            Face(new Vector3(0,0,-.2f),a,b);
            Face(a,c,d); Face(a,d,b);
            Face(c,e,f); Face(c,f,d);
            Face(new Vector3(0,0,.15f),f,e);
        }
        mesh = new Mesh {name="Beveled star",hideFlags=HideFlags.HideAndDontSave};
        mesh.SetVertices(points);
        mesh.SetTriangles(indices,0);
        mesh.RecalculateNormals();
        GetComponent<MeshFilter>().sharedMesh=mesh;
    }

    void OnDisable()
    {
        if (!mesh) return;
        if (Application.isPlaying) Destroy(mesh);
        else DestroyImmediate(mesh);
    }
}
