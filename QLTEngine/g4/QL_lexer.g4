grammar QL_lexer;

// +++ Lexer Constant Tokens
CONST_NUMBER : NUMBER 'n' ;
CONST_MONEY : NUMBER 'p' ;
CONST_PERCENT : NUMBER '%' ;

CONST_INDEX : INTEGER 'i' ;
CONST_CANDLES : INTEGER 'c' ;
CONST_LOTS : INTEGER 'l' ;
CONST_PAPERS : INTEGER 'pp' ;

CONST_TIME_ABSOLUTE : CONST_TIME_OF_DAY '_' (([0-2][0-9]) | ([3][0-1])) '.' (([0][0-9]) | ([1][0-2])) '.' ([0-9][0-9]) ;
CONST_TIME_OF_DAY : (([0-1][0-9]) | ([2][0-3])) ':' ([0-5][0-9]) ;
CONST_TIME_SECONDS : NUMBER 'S' ;
CONST_TIME_MINUTES : NUMBER 'M' ;
CONST_TIME_HOURS : NUMBER 'H' ;
CONST_TIME_DAYS : NUMBER 'D' ;
CONST_TIME_WEEKS : NUMBER 'W' ;

CONST_BOOL : ('true' | 'false') ;
CONST_NULL : 'null' ;

fragment NUMBER   : [0-9]+('.'[0-9]+)? ;
fragment INTEGER   : [0-9]+ ;

IDENT    : [a-zA-Z_][a-zA-Z_0-9]* ;

CONST_STRING
    : '"' CONST_STRING_Character* '"' Utf8_Suffix?
    ;

fragment CONST_STRING_Character
    : Single_Regular_String_Literal_Character
    | Simple_Escape_Sequence
    | Hexadecimal_Escape_Sequence
    | Unicode_Escape_Sequence
    ;

fragment Single_Regular_String_Literal_Character
    // anything but ", \, and New_Line_Character
    : ~["\\\u000D\u000A\u0085\u2028\u2029]
    ;

fragment Verbatim_String_Literal
    : '@"' Verbatim_String_Literal_Character* '"' Utf8_Suffix?
    ;

fragment Verbatim_String_Literal_Character
    : Single_Verbatim_String_Literal_Character
    | Quote_Escape_Sequence
    ;

fragment Single_Verbatim_String_Literal_Character
    : ~["]     // anything but quotation mark (U+0022)
    ;

fragment Quote_Escape_Sequence
    : '""'
    ;

fragment Simple_Escape_Sequence
    : '\\\'' | '\\"' | '\\\\' | '\\0' | '\\a' | '\\b' |
      '\\e'  | '\\f' | '\\n'  | '\\r' | '\\t' | '\\v'
    ;

fragment Hexadecimal_Escape_Sequence
    : '\\x' Hex_Digit Hex_Digit? Hex_Digit? Hex_Digit?
    ;
    
fragment Unicode_Escape_Sequence
    : '\\u' Hex_Digit Hex_Digit Hex_Digit Hex_Digit
    | '\\U' Hex_Digit Hex_Digit Hex_Digit Hex_Digit
            Hex_Digit Hex_Digit Hex_Digit Hex_Digit
    ;
    
fragment Hex_Digit
    : '0'..'9' | 'A'..'F' | 'a'..'f'
    ;

fragment Utf8_Suffix
    : 'u8' | 'U8'
    ;

// --- Lexer Constant Tokens

// +++ Lexer Spaces And Comments
WS       : [ \t\r\n]+ -> skip ;
COMMENT  : '//' ~[\r\n]* -> skip ;

DELIMITED_COMMENT : '/*' Delimited_Comment_Section* OP_MULT+ '/'  -> skip ;

fragment Delimited_Comment_Section
    : OP_DIV
    | OP_MULT* Not_Slash_Or_Asterisk
    ;

fragment Not_Slash_Or_Asterisk
    : ~('/' | '*')    // Any except SLASH or ASTERISK
    ;

// --- Lexer Spaces And Comments

// +++ Lexer Operator Tokens
SEPARATOR_SEQUENCE : ';' ; 

OP_ASSIGN : '=' ;
OP_ASSIGN_PLUS : '+=' ;
OP_ASSIGN_MINUS : '-=' ;
OP_ASSIGN_MULT : '*=' ;
OP_ASSIGN_DIV : '/=' ;

OP_PLUS : '+' ;
OP_MINUS : '-' ;
OP_MULT : '*' ;
OP_DIV : '/' ;

OP_LEFT_PARENTHESIS : '(' ;
OP_RIGHT_PARENTHESIS : ')' ;
// --- Lexer Operator Tokens


//statement :
//      IDENT OP_ASSIGN expr            # Assignment
//    | IDENT (OP_ASSIGN_PLUS | OP_ASSIGN_MINUS | OP_ASSIGN_MULT | OP_ASSIGN_DIV) expr            # Assignment_Math
//
//    | 'if' '(' expr ')' statement ('else' statement)?  # IfStmt
//    | 'while' '(' expr ')' statement  # WhileStmt
//    | '{' statement* '}'            # Block
//    ;

// +++ Parser Math Expressions
expression :
      expression (OP_MULT | OP_DIV) expression     # Math_MulDiv
    | expression (OP_PLUS | OP_MINUS) expression   # Math_AddSub
    //| OP_LEFT_PARENTHESIS expression OP_RIGHT_PARENTHESIS     # Paren
    //| NUMBER                        # Number
    //| IDENT                         # Variable
    ;

// --- Parser Math Expressions

