# Спецификация языка AshLang

AshLang — язык программирования, разработанный командой студентов ПГТУ.
Язык синтаксически близок к семейству C# и реализуется с его помощью.
Программа на языке AshLang представляет собой один файл с исходным кодом.

## Связь со спецификацией C#

Непосредственно, наш язык обладает теми же синтаксическими правилами как и всем известный С#.
Поэтому правила описанные для языка C# полностью(или почти полностью) совпадают с правилами
языка AshLang.

## Расширения и особенности синтаксиса AshLang

1. В отличие от C#, наш язык в качестве точки входа использует функцию func maz() -> int, которая возвращает 0 в случае 
   успешного завершения программы, и ненулевое значение при возникновении ошибки выполнения
2. Несмотря на схожесть языка AshLang и C#, мы добавили использование ключевого слова func для
   объявления функций, вместо классического типа слева.
3. Также добавили запись возвращаемого типа функции через стрелочку - "->", что по нашему мнению упростит
   восприятие.
4. В отличие от C#, множество модификаторов доступа урезано до 2 членов - public и private.

## Синтаксис и пример реализации кода на AshLang:

### Пример программы на AshLang, вычисляющей сумму двух чисел

```C#
func add(int a, int b) -> int {
    return a + b;
}

func maz() -> int {
    int x = 10;
    int y = 20;
    int result = add(x, y);

    print(result);
    return 0;
}
```

### Пример программы на AshLang, реализующего класс Worker

```C#
class Worker {
    public func SetWork(string newWork) -> void {
        if (newWork in m_masteredWorkTypes) {
            m_currentWork = newWork;
        }
        return;
    }
    
    public func GetWork() -> string {
        return m_currentWork;
    }
    
    public func MasterWork(string newWork) -> void {
        if (!(newWork in m_masteredWorkTypes)) {
            m_masteredWorkTypes.add(newWork);
        }
        return;
    }
    
    private string m_currentWork;
    private string[] m_masteredWorkTypes;
}

func maz() -> int {
    Worker Ivan = new Worker{
        m_currentWork = "Build",
        m_masteredWorkTypes = ["Build"]
    };
    
    Ivan.MasterWork("Cook");
    Ivan.SetWork("Cook");
    print(Ivan.GetWork());  /* ctdout: "Cook" */
}
```

## Система типов

В языке AshLang используется строгая типизация. Каждая переменная должна иметь строгий явный тип данных при объявлении.

Поддерживаемые типы данных:

1. `int` - целочисленный тип(3, -5, 0)
2. `bool` - булевый тип(true/false)
3. `string` - строковый тип. обязательно в двойных кавычках("Привет")
4. `void` - используется для функций, которые не возвращают никакого значения.
   Оно не является самостоятельным типом данных для переменных, а применяется
   исключительно в сигнатурах функций

## Лексика

1. Идентификатор — это последовательность букв английского алфавита, цифр и символов подчеркивания _, 
   которая начинается с буквы.

2. Ключевые слова — это зарезервированные последовательности букв, определяющие синтаксические конструкции языка.
   Они не могут использоваться в качестве идентификаторов. В языке AshLang используются следующие
   ключевые слова: func, class, extends, public, private, int, bool, string, void, return, if, else, while, for, in,
   true, false, null, new, this.

3. Регистр идентификаторов и ключевых слов имеет значение (язык является регистрозависимым, то есть 
   Class и class — разные сущности).

4. Литералы целых чисел (int) — это последовательности десятичных цифр:

   Литерал не может начинаться с 0, если он содержит более одной цифры.
   Литералы не содержат знак (знак минус обрабатывается как унарный оператор) и всегда обозначают положительные числа.
   Значение литерала должно помещаться в диапазон 32-битных целых чисел.

5. Литералы строк (string) — последовательность символов, заключенная в двойные кавычки ("текст").
Строковый литерал не может иметь неэкранированный перевод строки (`\r`, `\n`). Если необходимо записать специальный символ, то используется экранирование через обратный слэш (`\`):

   | Последовательность | Значение                     |
   | ------------------ | ---------------------------- |
   | `\n`               | Перенос строки (LF)          |
   | `\"`               | Двойная кавычка `"`          |
   | `\'`               | Одинарная кавычка `'`        |
   | `\0`               | Нулевой символ (NUL)         |
   | `\t`               | Табуляция (HT)               |
   | `\\`               | Обратный слэш `\`            |
   | `\r`               | Возврат каретки (CR)         |
   | `\f`               | Перевод страницы (FF)        |
   | `\a`               | Звуковой сигнал (BEL)        |


   Любая другая последовательность использования `\` будет считаться лексической ошибкой.

6. Комментарии и пробельные символы могут появляться между токенами и полностью игнорируются при синтаксическом разборе.

7. Комментарии в AshLang начинаются с /* и заканчиваются на */. Вложенные комментарии не допускаются.

8. Встроенные функции - print, readInt, readString, toInt, toString. Они могут переопределяться, 
   но этого делать не следует.

### Список пробельных символов:

| Символ                        | Код ASCII |
| ----------------------------- | --------- |
| Пробел  (SP)                  | 0x20      |
| Горизонтальная табуляция (HT) | 0x9       |
| Перенос строки (LF)           | 0x0A      |
| Возврат каретки (CR)          | 0x0D      |
| Form feed (FF)                | 0x0C      |

### Список ключевых слов AshLang

func (объявление функции)
class (объявление класса)
extends (реализация наследования)
public, private (модфикаторы доступа к полям и методам класса)
int, bool, string, void (типы данных)
if, else, while, for (управляющие конструкции)
true, false (логические литералы)
return (возврат значения из функции)
null (специальная нуль-ссылка)
new (создание экземпляра класса)
in (оператор принадлежности элемента к массиву)
this (ссылка на текущий экземпляр класса)

### Список лексемов

`=`, `==`, `!=`, `<`, `<=`, `>`, `>=`, `&&`, `||`, `^`, `!`, `+`, `-`, `*`, `/`, `.`

### Список прочих лексем

`[`, `]`, `(`, `)`, `{`, `}`, `,`, `;`, `->`

## Синтаксис

Синтаксис описан ниже в нотации EBNF (диалект ISO/IEC 14977:1996).
Допускаются только программы, которые сводятся к нетерминалу `program`.

```ebnf
program = { class_declaration | function_declaration } main_function end_of_file ;

(* Объявления (declarations): *)

class_declaration = "class" identifier [ "extends" identifier ] "{" { class_member } "}" ;

class_member = field_declaration | method_declaration ;

field_declaration = access_modifier parameter_declaration ";" ;

method_declaration = access_modifier function_declaration ;

access_modifier = "public" | "private" ;

function_declaration = "func" identifier "(" [ parameter_list ] ")" "->" ( type | "void" ) block ;

parameter_list = parameter_declaration { "," parameter_declaration } ;

parameter_declaration = type identifier ;

main_function = "func" main_function_identifier "("  ")" "->" main_function_return_type block ;

main_function_identifier = "maz" ;

main_function_return_type = "int" ;

(* Инструкции (statements): *)

block = { ( statement | variable_declaration ) } ;

variable_declaration = parameter_declaration [ "=" expression ] ";" ;

statement = block | empty_statement | expression_statement | return_statement | 
            if_statement | while_statement | for_statement ;

empty_statement = ";" ;

expression_statement = expression ";" ;

return_statement = "return" [ expression ] ";" ;

if_statement = "if" "(" expression ")" statement [ "else if" "(" expression ")" statement ] [ "else" statement ] ;

while_statement = "while" "(" expression ")" statement ;

for_statement = "for" "(" for_variable_declaration "," expression "," expression ")" statement;

for_variable_declaration = for_parameter_declaration "=" expression ;

for_parameter_declaration = "int" identifier

(* Выражения (expressions): *)

expression = assignment_expression ;

assignment_expression = logical_or_expression [ "=" assignment_expression ] ;

logical_or_expression = logical_xor_expression { "||" logical_xor_expression } ;

logical_xor_expression = logical_and_expression { "^" logical_and_expression } ;

logical_and_expression = equality_expression { "&&" equality_expression } ;

equality_expression = relational_expression { ( "==" | "!=" ) relational_expression } ;

relational_expression = additive_expression { ( "<" | "<=" | ">" | ">=" ) additive_expression } ;

additive_expression = multiplicative_expression { ( "+" | "-" ) multiplicative_expression } ;

multiplicative_expression = unary_expression { ( "*" | "/" ) unary_expression } ;

unary_expression = postfix_expression
    | "!" unary_expression
    | "-" unary_expression ;

postfix_expression = primary_expression { postfix_op } ;

postfix_op = "." identifier [ "(" [ expression_list ] ")" ]
    | "(" [ expression_list ] ")"
    | "[" expression "]" ;

primary_expression = "this"
    | "false"
    | "true"
    | "null"
    | integer_literal
    | string_literal
    | identifier
    | "(" expression ")"
    | "[" [ expression_list ] "]"
    | new_expression ;

expression_list = expression { "," expression } ;

new_expression = "new" identifier ( "{" [ expression_list ] "}" | "[" expression "]" { "[" expression "]" } { "[" "]" } )
    | "new" primitive_type "[" expression "]" { "[" expression "]" } { "[" "]" } ;

(* Прочие символы *)

type = ( primitive_type | identifier ) { "[" "]" } ;

primitive_type = "int"
    | "bool"
    | "string" ;

end_of_file = ? end of input ? ;

identifier = latin_letter { latin_letter | digit | "_" } ;

integer_literal = not_null_digit { digit } | null_digit ;

string_literal = '"' , { string_character | escape_sequence } , '"' ;

string_character = ? any character except '"', '\' '\n', '\r', ? ;

escape_sequence  = '\' ( 't' | 'n' | 'r' | 'f' | 'a' | '"' | "'" | '\' | '0' ) ;

letter = latin_letter;
latin_letter = latin_upper_case_letter | latin_lower_case_letter ;
latin_upper_case_letter = "A" | "B" | "C" | "D" | "E" | "F" | "G" | "H" | "I" | "J" | 
    "K" | "L" | "M" | "N" | "O" | "P" | "Q" | "R" | "S" | "T" | 
    "U" | "V" | "W" | "X" | "Y" | "Z" ;
latin_lower_case_letter = "a" | "b" | "c" | "d" | "e" | "f" | "g" | "h" | "i" | "j" | 
    "k" | "l" | "m" | "n" | "o" | "p" | "q" | "r" | "s" | "t" | 
    "u" | "v" | "w" | "x" | "y" | "z" ;

digit = null_digit | not_null_digit ;
null_digit = "0" ;
not_null_digit = "1" | "2" | "3" | "4" | "5" | "6" | "7" | "8" | "9" ;
```
