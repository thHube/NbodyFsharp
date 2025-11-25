namespace NBody

open Raylib_cs
open System.Numerics


type Body(position:Vector3, mass:float32, radius:float32) as self =     

    member val Position = position with get,set
    member val Velocity = Vector3.Zero with get, set
    member self.Mass = mass
    member self.Radius = radius




