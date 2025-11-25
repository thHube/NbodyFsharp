module Program 

open NBody
open Raylib_cs

open System.Numerics


[<EntryPoint>]
let main args =  
    Raylib.InitWindow(800, 600, "n-body sim")
    
    Raylib.SetExitKey(KeyboardKey.Null)

    let camera = Camera3D(Vector3(0f, 10f, 10f),
        Vector3.Zero, 
        Vector3.UnitY,
        60.0f,  
        CameraProjection.Perspective)


    let simulation = Simulation(0.1f, 10f, 1000f, 100000000f, 100) 
    let mutable windowClose = false
    while not windowClose do 
        simulation.Step(Raylib.GetFrameTime())

        Raylib.BeginDrawing()
        Raylib.ClearBackground(Color.RayWhite)

        Raylib.BeginMode3D(camera)

        Raylib.DrawGrid(10, 1.0f)
        simulation.DrawAll()

        Raylib.EndMode3D()


        Raylib.EndDrawing()

        windowClose <- Raylib.WindowShouldClose()
    0