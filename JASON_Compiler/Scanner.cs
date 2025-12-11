using JASON_Compiler;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

public enum Token_Class
{
    Constant, StringVal, String, Integer, Float, Read, Write, Repeat, Until, If, ElseIf, Else, Then, End, Return, Endl,
    Comment, Identifier, AssignOP, EqualOp, LessThanOp, GreaterThanOp, NotEqualOp, PlusOp, MinusOp, MultiplyOp,
    DivideOp, AndOp, OrOP, Semicolon, Comma, LParenthesis, RParenthesis, LBrace, RBrace,Main
}
namespace TINY_Compiler
{


    public class Token
    {
        public string lex;
        public Token_Class token_type;
    }

    public class Scanner
    {

        public List<Token> Tokens = new List<Token>();
        Dictionary<string, Token_Class> ReservedWords = new Dictionary<string, Token_Class>();
        Dictionary<string, Token_Class> Operators = new Dictionary<string, Token_Class>();

        public Scanner()
        {
            ReservedWords.Add("if", Token_Class.If);
            ReservedWords.Add("int", Token_Class.Integer);
            ReservedWords.Add("float", Token_Class.Float);
            ReservedWords.Add("read", Token_Class.Read);
            ReservedWords.Add("end", Token_Class.End);
            ReservedWords.Add("write", Token_Class.Write);
            ReservedWords.Add("else", Token_Class.Else);
            ReservedWords.Add("repeat", Token_Class.Repeat);
            ReservedWords.Add("until", Token_Class.Until);
            ReservedWords.Add("elseif", Token_Class.ElseIf);
            ReservedWords.Add("return", Token_Class.Return);
            ReservedWords.Add("endl", Token_Class.Endl);
            ReservedWords.Add("then", Token_Class.Then);
            ReservedWords.Add("string", Token_Class.String);
            ReservedWords.Add("main", Token_Class.Main);


            //Operators.Add(".", Token_Class.Dot);
            Operators.Add(";", Token_Class.Semicolon);
            Operators.Add(",", Token_Class.Comma);
            Operators.Add("(", Token_Class.LParenthesis);
            Operators.Add(")", Token_Class.RParenthesis);
            Operators.Add("{", Token_Class.LBrace);
            Operators.Add("}", Token_Class.RBrace);
            Operators.Add("=", Token_Class.EqualOp);
            Operators.Add("<", Token_Class.LessThanOp);
            Operators.Add(">", Token_Class.GreaterThanOp);
            Operators.Add("<>", Token_Class.NotEqualOp);
            Operators.Add("+", Token_Class.PlusOp);
            Operators.Add("–", Token_Class.MinusOp);
            Operators.Add("-", Token_Class.MinusOp);
            Operators.Add("*", Token_Class.MultiplyOp);
            Operators.Add("/", Token_Class.DivideOp);
            Operators.Add(":=", Token_Class.AssignOP);
            Operators.Add("&&", Token_Class.AndOp);
            Operators.Add("||", Token_Class.OrOP);





        }

        public void StartScanning(string SourceCode)
        {
            for (int i = 0; i < SourceCode.Length; i++)
            {
                int j = i;
                char CurrentChar = SourceCode[i];
                string CurrentLexeme = CurrentChar.ToString();

                if (Char.IsWhiteSpace(CurrentChar))
                    continue;

                if (CurrentChar.Equals('\"'))
                {
                    j = i + 1;

                    while (j < SourceCode.Length)
                    {
                        if (Char.IsWhiteSpace(SourceCode[j]))
                        {
                            j++;
                            continue;
                        }

                        if (SourceCode[j].Equals('\"'))
                        {
                            CurrentLexeme += SourceCode[j];
                            j++;
                            break;
                        }
                        CurrentChar = SourceCode[j];
                        CurrentLexeme += CurrentChar;
                        j++;
                    }

                    FindTokenClass(CurrentLexeme);
                    i = j - 1;
                }

                else if (i + 1 < SourceCode.Length && CurrentChar == '/' && SourceCode[i + 1] == '*') //check for i+1,j+1 to avoid out of index
                {
                    CurrentLexeme += SourceCode[i + 1];
                    j = i + 2;
                    while (j < SourceCode.Length)
                    {

                        if (Char.IsWhiteSpace(SourceCode[j]))
                        {
                            j++;
                            continue;
                        }
                        if (j + 1 < SourceCode.Length && SourceCode[j] == '*' && SourceCode[j + 1] == '/')
                        {
                            CurrentLexeme += SourceCode[j];// *
                            j++;
                            CurrentLexeme += SourceCode[j];// /
                            break;
                        }
                        CurrentChar = SourceCode[j];
                        CurrentLexeme += CurrentChar;
                        j++;
                    }

                    FindTokenClass(CurrentLexeme);
                    i = j;
                }

                else if (Char.IsLetter(CurrentChar)) //if you read a character 
                {  //for *,/," if lexeme start with them it will be include in the comment or string condition
                   //for multi * and division / will be dealt with here
                    j = i + 1;
                    if (j < SourceCode.Length) //check for out of index
                    {

                        CurrentChar = SourceCode[j];
                        while (j < SourceCode.Length && Char.IsLetterOrDigit(CurrentChar))   // || CurrentChar == '*' || CurrentChar == '/' || CurrentChar == '\"'|| Char.IsWhiteSpace(CurrentChar)))
                        {
                            CurrentLexeme += CurrentChar;
                            j++;
                            if (j < SourceCode.Length)
                                CurrentChar = SourceCode[j]; //for check if the next is digit,litter....
                            else
                                break;
                        }
                    }
                    FindTokenClass(CurrentLexeme);
                    i = j - 1;
                }

                else if (Char.IsDigit(CurrentChar))
                {
                    j = i + 1;
                    //Char.IsSeparator(CurrentChar)
                    while (j < SourceCode.Length && (Char.IsDigit(SourceCode[j]) || SourceCode[j].Equals('.')))
                    {
                        CurrentChar = SourceCode[j];
                        CurrentLexeme += CurrentChar;
                        j++;
                    }

                    FindTokenClass(CurrentLexeme);
                    i = j - 1;
                }

                else if (i + 1 < SourceCode.Length && CurrentChar == '<' && SourceCode[i + 1] == '>')
                {
                    CurrentLexeme += '>';
                    FindTokenClass(CurrentLexeme);
                    i++;
                }
                else if (i + 1 < SourceCode.Length && CurrentChar == ':' && SourceCode[i + 1] == '=')
                {
                    CurrentLexeme += '=';
                    FindTokenClass(CurrentLexeme);
                    i++;
                }
                else if (i + 1 < SourceCode.Length && CurrentChar == '&' && SourceCode[i + 1] == '&')
                {
                    CurrentLexeme += '&';
                    FindTokenClass(CurrentLexeme);
                    i++;
                }
                else if (i + 1 < SourceCode.Length && CurrentChar == '|' && SourceCode[i + 1] == '|')
                {
                    CurrentLexeme += '|';
                    FindTokenClass(CurrentLexeme);
                    i++;
                }
                else
                {
                    FindTokenClass(CurrentLexeme);
                }
            }

            TINY_Compiler.TokenStream = Tokens;
        }
        void FindTokenClass(string Lex)
        {
            Token_Class TC;
            Token Tok = new Token();
            Tok.lex = Lex;
            //Is it a reserved word?
            if (ReservedWords.ContainsKey(Lex))
            {
                Tok.token_type = ReservedWords[Lex];
                Tokens.Add(Tok);
            }
            //Is it an identifier?
            else if (isIdentifier(Lex))
            {
                Tok.token_type = Token_Class.Identifier;
                Tokens.Add(Tok);
            }
            //Is it a Constant?
            else if (isConstant(Lex))
            {
                Tok.token_type = Token_Class.Constant;
                Tokens.Add(Tok);
            }
            //Is it a String?
            else if (isString(Lex))
            {
                Tok.token_type = Token_Class.StringVal;
                Tokens.Add(Tok);
            }
            //Is it a Comment?
            else if (isComment(Lex))
            {
                Tok.token_type = Token_Class.Comment;
                //Tokens.Add(Tok);
            }
            //Is it an operator?
            else if (Operators.ContainsKey(Lex))
            {
                Tok.token_type = Operators[Lex];
                Tokens.Add(Tok);
            }
            //Is it an undefined?
            else
                Errors.Error_List.Add(Lex + " : UnMatched Lexeme ");
        }



        bool isIdentifier(string lex)
        {
            // Check if the lex is an identifier or not.
            Regex reg = new Regex(@"^[a-zA-Z][a-zA-Z0-9]*$");
            return reg.IsMatch(lex);
        }
        bool isConstant(string lex)
        {
            // Check if the lex is a constant (Number) or not.
            Regex reg = new Regex(@"^[0-9]+((\.)([0-9]+))?$");
            return reg.IsMatch(lex);
        }
        bool isString(string lex)
        {
            // Check if the lex is a String value or not.
            Regex reg = new Regex(@"^""(.|\s)*""$");
            return reg.IsMatch(lex);
        }
        bool isComment(string lex)
        {
            // Check if the lex is a Comment or not.
            Regex reg = new Regex(@"^/\*(.|\s)*\*/$");
            return reg.IsMatch(lex);
        }
    }
}
