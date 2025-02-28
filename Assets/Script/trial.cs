using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Microsoft.Psi;
using System;

public class trial : MonoBehaviour
{
    // Start is called before the first frame update
    static void Main(string[] args)
    {
        using (var p = Pipeline.Create())
        {
            // Create a store to write data to (change this path as you wish - the data will be stored there)
            var store = PsiStore.Create(p, "demo", "c:\\recordings");

            var sequence = Generators.Sequence(p, 0d, x => x + 0.1, 100, TimeSpan.FromMilliseconds(100));

            var sin = sequence.Select(t => Math.Sin(t));
            var cos = sequence.Select(t => Math.Cos(t));

            // Write the sin and cos streams to the store
            sequence.Write("Sequence", store);
            sin.Write("Sin", store);
            cos.Write("Cos", store);

            Console.WriteLine("Program will run for 10 seconds and terminate. Please wait ...");
            p.Run();
        }
    }
}
