module FamilyKnowledgeBase

open System
open System.Text


// --- ЗАВДАННЯ 2: ФАКТИ ---


let males = [ "petro"; "ivan"; "oleksii"; "andrii"; "danylo" ]
let females = [ "olena"; "maria"; "nataliia"; "marta" ]


let parent_relations = [
    ("petro", "ivan"); ("petro", "maria");
    ("olena", "ivan"); ("olena", "maria");
    ("ivan", "andrii"); ("ivan", "marta");
    ("nataliia", "andrii"); ("nataliia", "marta");
    ("maria", "danylo"); ("oleksii", "danylo")
]


let married_pairs = [
    ("petro", "olena"); ("olena", "petro");
    ("ivan", "nataliia"); ("nataliia", "ivan");
    ("maria", "oleksii"); ("oleksii", "maria")
]




let is_male person = List.contains person males
let is_female person = List.contains person females


let get_children person =
    parent_relations
    |> List.filter (fun (p, c) -> p = person)
    |> List.map snd


let get_parents person =
    parent_relations
    |> List.filter (fun (p, c) -> c = person)
    |> List.map fst

Console.OutputEncoding <- Encoding.UTF8

// --- ЗАВДАННЯ 4: ПРАВИЛА ---


let get_grandparents person =
    let parents_of_person = get_parents person
    parents_of_person 
    |> List.collect get_parents


let get_siblings person =
    let my_parents = get_parents person
    my_parents
    |> List.collect get_children
    |> List.distinct
    |> List.filter (fun sibling -> sibling <> person)

// --- ЗАВДАННЯ 3 та 4: ЗАПИТИ (Main) ---

[<EntryPoint>]
let main argv =
    printfn "--- ЗАВДАННЯ 3: Базові запити ---"

    
    printfn "\n1. Діти Олени:"
    get_children "olena" |> List.iter (printfn "- %s")

    
    printfn "\n2. Батьки Андрія:"
    get_parents "andrii" |> List.iter (printfn "- %s")

    
    printfn "\n3. Діти Петра:"
    get_children "petro" |> List.iter (printfn "- %s")

    
    printfn "\n4. Усі жінки:"
    females |> List.iter (printfn "- %s")

    
    printfn "\n5. Усі чоловіки:"
    males |> List.iter (printfn "- %s")

    printfn "\n--- ЗАВДАННЯ 4: Запити до правил ---"

    
    printfn "\n6. Дідусі/бабусі Марти:"
    get_grandparents "marta" |> List.iter (printfn "- %s")

    
    printfn "\n7. Дідусі/бабусі дітей Івана:"
    let ivans_children = get_children "ivan"
    ivans_children |> List.iter (fun child ->
        let gps = get_grandparents child
        gps |> List.iter (fun gp -> printfn "Дитина: %s -> Дідусь/Бабуся: %s" child gp)
    )

    
    printfn "\n8. Пари братів/сестер (знайдені через перебір всіх осіб):"
    let all_people = males @ females
    all_people |> List.iter (fun p ->
        let sibs = get_siblings p
        if not (List.isEmpty sibs) then
            sibs |> List.iter (fun s -> 
                
                if p < s then printfn "%s та %s" p s
            )
    )

    0 // Exit code