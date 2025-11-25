namespace NBody

open System
open System.Numerics

open Raylib_cs


type Simulation(radius: float32, side: float32, minMass:float32, maxMass:float32, bodyCount:int) as self = 

    let halfSide = side * 0.5f
    let rand = Random()
    let massInterval = maxMass - minMass
    let randomMass() = massInterval * Convert.ToSingle(rand.NextDouble()) + minMass

    let GravConstant =  6.67e-11f

    /// Create a single body for the simulation
    let createBody() = 
        let (x, y, z ) = (
            rand.NextSingle() * side - halfSide,
            rand.NextSingle() * side - halfSide, 
            rand.NextSingle() * side - halfSide)

        Body(Vector3(x, y, z),randomMass(),  radius) 

    let mutable bodies = [ for i in 0 .. bodyCount -> createBody() ]          
    
    /// Draw all the bodies on the current scene
    member self.DrawAll() = 
        for body in bodies do
            Raylib.DrawSphere(body.Position, Convert.ToSingle(body.Radius), Color.Red)

    /// Perform one simulation step with the given delta t 
    member self.Step(dt:float32) =  
        for i in 0 .. bodyCount do 
            let mutable acceleration = Vector3.Zero
            for j in 0 .. bodyCount do
                if i <> j then 
                    let rvec = bodies[i].Position - bodies[j].Position
                    let acc = -1.0f * GravConstant * bodies[j].Mass / rvec.LengthSquared()

                    let runit = Vector3.Normalize(rvec)
                    acceleration <- acceleration + (acc * runit)
            
            bodies[i].Velocity <- bodies[i].Velocity + acceleration * dt

        for i in 0 .. bodyCount do 
            bodies[i].Position <- bodies[i].Velocity * dt + bodies[i].Position
            let pos = bodies[i].Position

            // constrain the simulation to the active space
            if pos.X < -halfSide or pos.X > halfSide then 
                bodies[i].Velocity <- Vector3(-bodies[i].Velocity.X, bodies[i].Velocity.Y, bodies[i].Velocity.Z)

            if pos.Y < -halfSide or pos.Y > halfSide then 
                bodies[i].Velocity <- Vector3(bodies[i].Velocity.X, -bodies[i].Velocity.Y, bodies[i].Velocity.Z)

            if pos.Z < -halfSide or pos.Z > halfSide then 
                bodies[i].Velocity <- Vector3(bodies[i].Velocity.X, bodies[i].Velocity.Y, -bodies[i].Velocity.Z)

