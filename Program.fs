[<EntryPoint>]
let main argv = 
    let add x y = x + y
    let multiply x y = x * y

    let result1 = multiply (add 3 4) 5
    let result2 = 3 |> add 4 |> multiply 5

    printfn "result1 = %d" result1
    printfn "result2 = %d" result2
    0