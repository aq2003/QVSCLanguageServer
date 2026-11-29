grammar QL_parser;
//options { tokenVocab = QL_lexer; }
import QL_lexer;

program   : primary_expression + EOF ;

// +++ Expression
primary_expression
    : const_expression
    | identifier_expression
    | parenthesized_expression
    | member_access_expression
    | call_expression
    | index_expression
    | collection_expression
//    | null_conditional_index_expression
//    | this_access
//    | base_access
//    | post_increment_expression
//    | post_decrement_expression
//    | null_forgiving_expression
//    | array_creation_expression
//    | object_creation_expression
//    | delegate_creation_expression
//    | anonymous_object_creation_expression
//    | typeof_expression
//    | sizeof_expression
//    | checked_expression
//    | unchecked_expression
//    | default_value_expression
//    | nameof_expression
//    | anonymous_method_expression
//    | pointer_member_access_expression     // unsafe code support
//    | pointer_index_expression    // unsafe code support
//    | stackalloc_expression
//    | interpolated_string_expression
//    | tuple_literal
//    | null_conditional_member_access_expression
    ;

const_expression :
        CONST_NUMBER
        | CONST_MONEY
        | CONST_PERCENT        
        | CONST_INDEX        
        | CONST_CANDLES        
        | CONST_LOTS        
        | CONST_PAPERS        
        | CONST_TIME_ABSOLUTE        
        | CONST_TIME_OF_DAY        
        | CONST_TIME_SECONDS        
        | CONST_TIME_MINUTES        
        | CONST_TIME_HOURS        
        | CONST_TIME_DAYS        
        | CONST_TIME_WEEKS        
        | CONST_BOOL        
        | CONST_NULL
        | CONST_STRING
    ;

identifier_expression
    : IDENT
    ;

parenthesized_expression
    : '(' expression ')'
    ;

member_access_expression
    : primary_expression '.' identifier_expression
    ;
// --- Expression

// +++ Function call
call_expression
    : primary_expression '(' argument_list? ')'
    ;

argument_list
    : argument (',' argument)*
    ;

argument
    : argument_name? argument_value
    ;

argument_name
    : IDENT ':'
    ;

argument_value : expression ;

// --- Function call

// +++ Index Expression
// Expected type of argument := (index || string || candles || time || time_span)
// Unexpected type of argument causes runtime exception
index_expression
    : primary_expression '[' argument ']'
    ;

// --- Index Expression

// +++ Collection Expression
collection_expression
    : '(' (collection_element (',' collection_element)*)? ')'
    ;

collection_element
    : expression_element
    | spread_element
    ;

expression_element
    : expression
    ;

spread_element
    : '..' expression
    ;

// --- Collection Expression

unary_expression
    : primary_expression
    | '+' unary_expression
    | '-' unary_expression
    | '!' unary_expression
    //| '~' unary_expression
    //| '^' unary_expression
    //| pre_increment_expression
    //| pre_decrement_expression
    //| cast_expression
    //| await_expression
    //| pointer_indirection_expression    // unsafe code support
    //| addressof_expression              // unsafe code support
    ;

// number * number = number
// number * index = index
// number * candles = candles
// number * lots = lots
// number * papers = papers
// number * percent = number
// number * money = money
// number * seconds = seconds
// number * minutes = minutes
// number * hours = hours
// number * days = days
// number * weeks = weeks
//
// index * number = index
// candles * number = candles
// lots * number = lots
// papers * number = papers
// percent * number = number
// money * number = money
// seconds * number = seconds
// minutes * number = minutes
// hours * number = hours
// days * number = days
// weeks * number = weeks
//
// percents * index = index
// percents * candles = candles
// percents * lots = lots
// percents * papers = papers
// percents * number = number
// percents * money = money
// percents * seconds = seconds
// percents * minutes = minutes
// percents * hours = hours
// percents * days = days
// percents * weeks = weeks
//
// index * percents = index
// candles * percents = candles
// lots * percents = lots
// papers * percents = papers
// number * percent = number
// money * number = money
// seconds * number = seconds
// minutes * number = minutes
// hours * number = hours
// days * number = days
// weeks * number = weeks
//
// money * lots = money
// money * papers = money
// lots * money = money
// papers * money = money
//
// lots * papers = papers
// papers * lots = papers
//
multiplicative_expression
    : expression
    | multiplicative_expression '*' expression
    | multiplicative_expression '/' expression
    | multiplicative_expression '%' expression
    ;

additive_expression
    : multiplicative_expression
    | additive_expression '+' multiplicative_expression
    | additive_expression '-' multiplicative_expression
    ;

relational_expression
    : additive_expression
    | relational_expression '<' additive_expression
    | relational_expression '>' additive_expression
    | relational_expression '<=' additive_expression
    | relational_expression '>=' additive_expression
    ;

equality_expression
    : relational_expression
    | equality_expression '==' relational_expression
    | equality_expression '!=' relational_expression
    ;

conditional_and_expression
    : equality_expression
    | conditional_and_expression '&' equality_expression
    ;

conditional_or_expression
    : conditional_and_expression
    | conditional_or_expression '|' conditional_and_expression
    ;

conditional_expression
    : conditional_or_expression
    | conditional_or_expression '?' expression ':' expression
    ;

lambda_expression
    : anonymous_function_body
    ;

anonymous_function_body
    :  block
    ;

assignment
    : simple_assignment
    | compound_assignment
    ;

simple_assignment
    : unary_expression '=' expression
    ;

compound_assignment
    : unary_expression compound_assignment_operator expression
    ;

compound_assignment_operator
    : '+=' | '-=' | '*=' | '/=' | '%=' | '&=' | '|='
    ;

expression
    : non_assignment_expression
    | assignment
    ;

non_assignment_expression
    : conditional_expression
    | lambda_expression
    ;

boolean_expression
    : expression
    ;

block
    : '{' process_competition '}'
    ;

process_competition
    : process_cooperation
    | process_cooperation '||' process_competition
    ;
    
process_cooperation
    : process_alternative
    | process_alternative '&&' process_cooperation
    ;  
    
process_alternative
    : process_sequence
    | process_sequence '??' process_alternative
    ;

process_sequence
    : activity
    | activity ';' process_competition
    ;

statement
    : labeled_statement
    | declaration_statement
    | embedded_statement
    ;

embedded_statement
    : block
    | empty_statement
    | expression_statement
    | iteration_statement
    ;
