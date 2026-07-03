[<EntryPoint>]
let main argv = 
    let name = 
        if argv.Length > 0 then argv.[0]
        else "Аноним"
    printf "Привет, %s! Добро пожаловать в F#!" name 
    0
