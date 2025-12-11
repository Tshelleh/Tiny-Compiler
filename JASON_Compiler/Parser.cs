using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.AxHost;

namespace TINY_Compiler
{
    public class Node
    {
        public List<Node> Children = new List<Node>();
        
        public string Name;
        public Node(string N)
        {
            this.Name = N;
        }
    }
    public class Parser
    {
        int InputPointer = 0;
        List<Token> TokenStream;
        public  Node root;
        
        public Node StartParsing(List<Token> TokenStream)
        {
            this.InputPointer = 0;
            this.TokenStream = TokenStream;
            root = new Node("program");
            root.Children.Add(program());
            return root;
        }
        Node Function_call()
        {
            Node fun_call =null;
            
                        fun_call = new Node("Function_call");
                        fun_call.Children.Add(match(Token_Class.Identifier));
                        fun_call.Children.Add(match(Token_Class.LParenthesis));
                        fun_call.Children.Add(Arg_List());
                        fun_call.Children.Add(match(Token_Class.RParenthesis));
                  
            return fun_call;
        }
        
        Node Arg_List()
        {
            Node args=null;
            if (InputPointer < TokenStream.Count && ( TokenStream[InputPointer].token_type.Equals(Token_Class.Identifier)||
                 TokenStream[InputPointer].token_type.Equals(Token_Class.Constant) ||
                 TokenStream[InputPointer].token_type.Equals(Token_Class.StringVal)))
            { 
                args = new Node("Argument List");
                args.Children.Add(Expression());
                args.Children.Add(Arg_List_Tail());
            }
            return args;
        }

        Node Arg_List_Tail()
        {
            Node args = null;
            if (InputPointer < TokenStream.Count && TokenStream[InputPointer].token_type.Equals(Token_Class.Comma))
            {
                args = new Node("Argument List Tail");
                args.Children.Add(match(Token_Class.Comma));
                args.Children.Add(Expression());
                args.Children.Add(Arg_List_Tail());
            }
            return args;
        }


        Node Term()
        {
            Node term = null;

            if (InputPointer < TokenStream.Count && TokenStream[InputPointer].token_type.Equals(Token_Class.Identifier))
            {
                term = new Node("Term");
                if (InputPointer + 1 < TokenStream.Count && TokenStream[InputPointer + 1].token_type.Equals(Token_Class.LParenthesis))
                {
                    term.Children.Add(Function_call());

                }
                else
                {
                    term.Children.Add(match(Token_Class.Identifier));
                }
            }
            else {
                term = new Node("Term");
                term.Children.Add(match(Token_Class.Constant));
            }
            return term;
        }

        Node Equation()
        {
            Node fun_call = null;
             if (InputPointer < TokenStream.Count && TokenStream[InputPointer].token_type.Equals(Token_Class.LParenthesis)){
                    fun_call = new Node("Equation");
                    fun_call.Children.Add(match(Token_Class.LParenthesis));
                    fun_call.Children.Add(Term());
                    fun_call.Children.Add(Equation_Tail());
                    fun_call.Children.Add(match(Token_Class.RParenthesis));
                    fun_call.Children.Add(Equation_Tail());
             }
             else {
                    fun_call = new Node("Equation");
                    fun_call.Children.Add(Term());
                    fun_call.Children.Add(Equation_Tail());
             }
            
           
            // MessageBox.Show("Success");
            return fun_call;
        }

        Node Equation_Tail()
        {
            Node eq = null;
            if (InputPointer < TokenStream.Count)
            {
                Token_Class c = TokenStream[InputPointer].token_type;
                if (c.Equals(Token_Class.PlusOp) || c.Equals(Token_Class.MinusOp) ||
                    c.Equals(Token_Class.MultiplyOp) || c.Equals(Token_Class.DivideOp))//arth
                {
                    eq = new Node(" Equation Tail ");
                    eq.Children.Add(Arithmetic_Op());
                    eq.Children.Add(Equation());
                }
            }
            return eq;
        }

        Node Arithmetic_Op()
        {
            Node arth = null;

            arth = new Node("Arithmetic_Op");
            if (InputPointer < TokenStream.Count && TokenStream[InputPointer].token_type.Equals(Token_Class.PlusOp))
            {
                arth.Children.Add(match(Token_Class.PlusOp));
            }
            else if (InputPointer < TokenStream.Count && TokenStream[InputPointer].token_type.Equals(Token_Class.MinusOp))
            {
                arth.Children.Add(match(Token_Class.MinusOp));
            }
            else if (InputPointer < TokenStream.Count && TokenStream[InputPointer].token_type.Equals(Token_Class.DivideOp))
            {
                arth.Children.Add(match(Token_Class.DivideOp));
            }
            else  {
                arth.Children.Add(match(Token_Class.MultiplyOp));
            }
            return arth;
        }

        Node Expression()
        {
            Token_Class current_T = TokenStream[InputPointer].token_type;
            Token_Class next_T = TokenStream[InputPointer+1].token_type;

            Node Exp = null;

            if (InputPointer < TokenStream.Count&&(TokenStream[InputPointer].token_type.Equals(Token_Class.Identifier)|| TokenStream[InputPointer].token_type.Equals(Token_Class.Constant)))  //term
            {
                Exp = new Node(" Expression");
                if (InputPointer+1 < TokenStream.Count && (TokenStream[InputPointer + 1].token_type.Equals(Token_Class.PlusOp)|| TokenStream[InputPointer + 1].token_type.Equals(Token_Class.MinusOp) ||          //arth
                    TokenStream[InputPointer + 1].token_type.Equals(Token_Class.MultiplyOp) || TokenStream[InputPointer + 1].token_type.Equals(Token_Class.DivideOp)))
                {
                    Exp.Children.Add(Equation());

                }
                else
                {
                    Exp.Children.Add(Term());
                }
            }
            else 
            {
                Exp = new Node(" Expression");
                Exp.Children.Add(match(Token_Class.StringVal));
            }
            return Exp;
        }



        Node assignment_statement()
        {
            Node assiState = null;
           
                    assiState = new Node("assignment_statement");
                    assiState.Children.Add(match(Token_Class.Identifier));
                    assiState.Children.Add(match(Token_Class.AssignOP));
                    assiState.Children.Add(Expression());
                    assiState.Children.Add(match(Token_Class.Semicolon));

            return assiState;
        }

        Node datatype()
        {
            Node dt = null;
           
                dt = new Node("datatype");
                if (InputPointer < TokenStream.Count&&TokenStream[InputPointer].token_type.Equals(Token_Class.String))
                    dt.Children.Add(match(Token_Class.String));

                else if (InputPointer < TokenStream.Count && TokenStream[InputPointer].token_type.Equals(Token_Class.Float))
                    dt.Children.Add(match(Token_Class.Float));

                else
                    dt.Children.Add(match(Token_Class.Integer));
           
            return dt;
        }

        Node declaration_statement()
        {
            Node decState = null;
            
                    decState = new Node("declaration_statement");
                    decState.Children.Add(datatype());
                    decState.Children.Add(Identifier_List());
                    decState.Children.Add(match(Token_Class.Semicolon));
               
            return decState;
        }


        Node Identifier_List()
        {
              Node  Ident = new Node("Identifier_List");
                Ident.Children.Add(match(Token_Class.Identifier));
                Ident.Children.Add(Identifier_List_Tail());
          
            return Ident;
        }

        Node Identifier_List_Tail()
        {
            Node Ident = null;
            if (InputPointer < TokenStream.Count)
            {
                if (TokenStream[InputPointer].token_type.Equals(Token_Class.AssignOP))  //assval
                {
                    Ident = new Node("Identifier_List_Tail");
                    Ident.Children.Add(AssignOpVal());
                    Ident.Children.Add(Identifier_List_Tail());
                }
                else if (TokenStream[InputPointer].token_type.Equals(Token_Class.Comma))
                {
                    Ident = new Node("Identifier_List_Tail");
                    Ident.Children.Add(match(Token_Class.Comma));
                    Ident.Children.Add(match(Token_Class.Identifier));
                    Ident.Children.Add(Identifier_List_Tail());
                }
            }
            return Ident;
        }

        Node AssignOpVal()
        {
            Node ass_val = null;
           
                ass_val = new Node("AssignOpVal");
                ass_val.Children.Add(match(Token_Class.AssignOP));
                ass_val.Children.Add(Expression());
           
            return ass_val;
        }

       /* Node Value()
        {
            Node Value = null;

            Value = new Node("Value");
            if (InputPointer < TokenStream.Count && TokenStream[InputPointer].token_type.Equals(Token_Class.Constant))
            {
                Value.Children.Add(match(Token_Class.Constant));
            }
            else if (InputPointer < TokenStream.Count && TokenStream[InputPointer].token_type.Equals(Token_Class.Identifier))
            {
                Value.Children.Add(match(Token_Class.Identifier));
            }
            else
            { 
                Value.Children.Add(match(Token_Class.StringVal));
            }
  
            return Value;
        }
       */

        Node write_statement()
        {
            Node writeState = null;
           
                    writeState = new Node("write_statement");
                    writeState.Children.Add(match(Token_Class.Write));
                    writeState.Children.Add(write_statement_D());

            return writeState;
        }

        Node write_statement_D()
        {
            Node writeState = null;
           
                if (InputPointer < TokenStream.Count&&(TokenStream[InputPointer].token_type.Equals(Token_Class.Identifier) || TokenStream[InputPointer].token_type.Equals(Token_Class.Constant) || TokenStream[InputPointer].token_type.Equals(Token_Class.StringVal))) //expre
                {
                    writeState = new Node("write_statement_D");
                    writeState.Children.Add(Expression());
                    writeState.Children.Add(match(Token_Class.Semicolon));
                }
                else 
                {
                    writeState = new Node("write_statement_D");
                    writeState.Children.Add(match(Token_Class.Endl));
                    writeState.Children.Add(match(Token_Class.Semicolon));
                }
          
            return writeState;
        }


        Node read_statement()
        {
            Node readState = null;
           
                    readState = new Node("read_statement");
                    readState.Children.Add(match(Token_Class.Read));
                    readState.Children.Add(match(Token_Class.Identifier));
                    readState.Children.Add(match(Token_Class.Semicolon));
               
            return readState;
        }

        Node Return_Statement()
        {
            Node readState = null;
            
                    readState = new Node("Return_Statement");
                    readState.Children.Add(match(Token_Class.Return));
                    readState.Children.Add(Expression());
                    readState.Children.Add(match(Token_Class.Semicolon));

            return readState;
        }


        Node condition()
        {
            Node cond = null;
                    cond = new Node("condition");
                    cond.Children.Add(match(Token_Class.Identifier));
                    cond.Children.Add(condition_operation());
                    cond.Children.Add(Term());
            return cond;
        }

        Node condition_operation()
        {
            Node condOp = new Node("condition_operation");

            if (InputPointer < TokenStream.Count && TokenStream[InputPointer].token_type.Equals(Token_Class.EqualOp))
            {
                condOp.Children.Add(match(Token_Class.EqualOp)); }

            else if (InputPointer < TokenStream.Count && TokenStream[InputPointer].token_type.Equals(Token_Class.LessThanOp))
            {
                condOp.Children.Add(match(Token_Class.LessThanOp)); }

            else if (InputPointer < TokenStream.Count && TokenStream[InputPointer].token_type.Equals(Token_Class.GreaterThanOp))
            {
                condOp.Children.Add(match(Token_Class.GreaterThanOp)); }

            else
            {
                condOp.Children.Add(match(Token_Class.NotEqualOp)); }

            return condOp;
        }


        Node condition_statement()
        {
            Node conState =  new Node("condition_statement");
                    conState.Children.Add(condition());
                    conState.Children.Add(condition_statementD());

            return conState;
        }



        Node condition_statementD()
        {
            Node conStateD = null;
            if (InputPointer < TokenStream.Count)
            {
                if (TokenStream[InputPointer].token_type.Equals(Token_Class.AndOp)
                    || TokenStream[InputPointer].token_type.Equals(Token_Class.OrOP))
                {
                    conStateD=new Node("condition_statementD");
                    conStateD.Children.Add(bool_operator());
                    conStateD.Children.Add(condition());
                    conStateD.Children.Add(condition_statementD());
                }
            }
            return conStateD;
        }


        Node bool_operator()
        {
            Node boolOp = new Node("bool_operator");
            if(InputPointer < TokenStream.Count&&TokenStream[InputPointer].token_type.Equals(Token_Class.AndOp))
                boolOp.Children.Add(match(Token_Class.AndOp));
            else
            boolOp.Children.Add(match(Token_Class.OrOP));

            return boolOp;
        }
        // Implement your logic here
        /*
         If_Statement:

        If_Statement →if- conState- then- Statements_List  If_Tail
        If_Tail →  Else_If_Statement |Else_Statement | end

        Statements_List → Statement Statements_List | ε      
        Statement → Read_Statement | Write_Statement | Declaration_Statement |
                                          Assignment_Statement

         */
        Node IfStatement()
        {
            Node ifState = null;
            
                    ifState = new Node("IfStatement");
                    ifState.Children.Add(match(Token_Class.If));
                    ifState.Children.Add(condition_statement());
                    ifState.Children.Add(match(Token_Class.Then));
            if (TokenStream[InputPointer].token_type.Equals(Token_Class.Return))
            {
                Node statList = new Node("statement");
                statList.Children.Add(Return_Statement());
            }
            else
                ifState.Children.Add(statement_list());
           ifState.Children.Add(if_tail());
       
            return ifState;
        }

        Node if_tail()
        {
            Node if_tail = new Node("If Tail");
           
                if (InputPointer < TokenStream.Count && TokenStream[InputPointer].token_type.Equals(Token_Class.ElseIf))
                {
                    if_tail.Children.Add(Else_If_Statement());
                }

                else if (InputPointer < TokenStream.Count && TokenStream[InputPointer].token_type.Equals(Token_Class.Else))
                {
                    if_tail.Children.Add(Else_Statement());
                }
                else
                {
                    if_tail.Children.Add(match(Token_Class.End));
                }
          
            return if_tail;
        }

        Node statement_list()
        {
            Node statList = null;
            if (InputPointer < TokenStream.Count)
            {
                if (TokenStream[InputPointer].token_type.Equals(Token_Class.Write) ||
                    TokenStream[InputPointer].token_type.Equals(Token_Class.Read) ||
                    TokenStream[InputPointer].token_type.Equals(Token_Class.Integer) ||
                    TokenStream[InputPointer].token_type.Equals(Token_Class.Float) ||
                    TokenStream[InputPointer].token_type.Equals(Token_Class.String) ||
                    TokenStream[InputPointer].token_type.Equals(Token_Class.Identifier)||
                    TokenStream[InputPointer].token_type.Equals(Token_Class.Repeat)||
                     TokenStream[InputPointer].token_type.Equals(Token_Class.If))
                {
                    statList = new Node("statement_list");
                    statList.Children.Add(statement());
                    statList.Children.Add(statement_list());
                }
               /* else if (TokenStream[InputPointer].token_type.Equals(Token_Class.Return)){
                    statList = new Node("statement");
                    statList.Children.Add(Return_Statement());
                }*/
            }
            return statList;
        }

        Node statement()
        {
            Node state = null;
            if (InputPointer < TokenStream.Count)
            {
                if (TokenStream[InputPointer].token_type.Equals(Token_Class.Write))
                {
                    state = new Node("statement");
                    state.Children.Add(write_statement());
                }
                else if (TokenStream[InputPointer].token_type.Equals(Token_Class.Read))
                {
                    state = new Node("statement");
                    state.Children.Add(read_statement());
                }
                else if (TokenStream[InputPointer].token_type.Equals(Token_Class.Integer) ||
                TokenStream[InputPointer].token_type.Equals(Token_Class.Float) ||
                TokenStream[InputPointer].token_type.Equals(Token_Class.String))
                {
                    state = new Node("statement");
                    state.Children.Add(declaration_statement());
                }
                else if (InputPointer+1 < TokenStream.Count && TokenStream[InputPointer].token_type.Equals(Token_Class.Identifier)
                    && TokenStream[InputPointer+1].token_type.Equals(Token_Class.AssignOP))
                {
                    state = new Node("statement");
                    state.Children.Add(assignment_statement());
                }
                else if (TokenStream[InputPointer].token_type.Equals(Token_Class.Identifier))
                {
                    state = new Node("statement");
                    state.Children.Add(condition_statement());
                }
                else if (TokenStream[InputPointer].token_type.Equals(Token_Class.If))
                {
                    state = new Node("statement");
                    state.Children.Add(IfStatement());
                }
                else if (TokenStream[InputPointer].token_type.Equals(Token_Class.Repeat))
                {
                    state = new Node("statement");
                    state.Children.Add(repeat_statement());
                }
            }
            return state;
        }

        Node Else_If_Statement()
        {
            Node statList = new Node("Else_If_Statement");
            
                    statList.Children.Add(match(Token_Class.ElseIf));
                    statList.Children.Add(condition_statement());
                    statList.Children.Add(match(Token_Class.Then));
                    statList.Children.Add(statement_list());
                    statList.Children.Add(if_tail());
                 
            return statList;
        }

        Node Else_Statement()
        {
            Node statList = new Node("Else_Statement");
                    statList.Children.Add(match(Token_Class.Else));
                    statList.Children.Add(statement_list());
                    statList.Children.Add(match(Token_Class.End));
            
            return statList;
        }


        Node repeat_statement()
        {
            Node repeatState = null;
                    repeatState = new Node("repeat_statement");
                    repeatState.Children.Add(match(Token_Class.Repeat));
                    repeatState.Children.Add(statement_list());
                    repeatState.Children.Add(match(Token_Class.Until));
                    repeatState.Children.Add(condition_statement());
            return repeatState;
        }
        Node function_name()
        {
            Node function_name = null;
                function_name = new Node("FunctionName");
                if (TokenStream[InputPointer].token_type.Equals(Token_Class.Identifier))
                function_name.Children.Add(match(Token_Class.Identifier));
            return function_name;
        }
        Node parameter()
        {
            Node parameter = null;
            if (InputPointer + 1 < TokenStream.Count)
            {
                parameter = new Node(TokenStream[InputPointer + 1].lex);
            }
            else
            {
                parameter = new Node("Parameter");
            }
            parameter.Children.Add(datatype());
                parameter.Children.Add(match(Token_Class.Identifier));
            return parameter;
        }

        Node parameter_list()
        { 
            Node parameter_l = null;
            parameter_l = new Node("Parameter_list");
            parameter_l.Children.Add(parameter());
            parameter_l.Children.Add(Parameter_list_d());
            return parameter_l;
        }

        Node Parameter_list_d()
        {
            Node parameter_l = null;
            if (InputPointer < TokenStream.Count)
            {
                if (TokenStream[InputPointer].token_type.Equals(Token_Class.Comma))
                {
                    parameter_l = new Node("Parameter_list_tail");
                    parameter_l.Children.Add(match(Token_Class.Comma));
                    parameter_l.Children.Add(parameter());
                    parameter_l.Children.Add(Parameter_list_d());
                }
            }
            return parameter_l;
        }

        Node function_declaration()
        {
            Node function_declaration = null;
                function_declaration = new Node("function_declaration");
                function_declaration.Children.Add(datatype());
                function_declaration.Children.Add(function_name());
                function_declaration.Children.Add(match(Token_Class.LParenthesis));
                function_declaration.Children.Add(parameter_list());
                function_declaration.Children.Add(match(Token_Class.RParenthesis));
            return function_declaration;
        }
        Node function_body()
        {
            Node function_body = null;
         
                    function_body = new Node("function_body");
                    function_body.Children.Add(match(Token_Class.LBrace));
                    function_body.Children.Add(statement_list());
                    function_body.Children.Add(Return_Statement());
                    function_body.Children.Add(match(Token_Class.RBrace));

            return function_body;
        }

        Node function_statement()
        {
            Node function_statement = null;
            if (InputPointer + 1 < TokenStream.Count){
                function_statement = new Node(TokenStream[InputPointer + 1].lex + "_function");
            }
            else{
                function_statement = new Node("function statement");
            }
            function_statement.Children.Add(function_declaration());
                function_statement.Children.Add(function_body());

            return function_statement;
        }
        Node main_function()
        {
            Node main_function = null;
                main_function = new Node("main_function");
                main_function.Children.Add(datatype());
                main_function.Children.Add(match(Token_Class.Main));
                main_function.Children.Add(match(Token_Class.LParenthesis));
                main_function.Children.Add(match(Token_Class.RParenthesis));
                main_function.Children.Add(function_body());
            return main_function;
        }

        Node program()
        {
            Node program = null;
              program = new Node("function_statement_list and Main");
              program.Children.Add(function_statement_list());
              program.Children.Add(main_function());

            MessageBox.Show("Success");
            return program;
        }

        Node function_statement_list()
        {
            Node function_list = null;
                if (InputPointer + 1 < TokenStream.Count && TokenStream[InputPointer + 1].token_type.Equals(Token_Class.Identifier))
                {
                   if (TokenStream[InputPointer].token_type.Equals(Token_Class.Integer) ||
                       TokenStream[InputPointer].token_type.Equals(Token_Class.Float) ||
                       TokenStream[InputPointer].token_type.Equals(Token_Class.String))
                   {
                        function_list = new Node("function_statement_list");
                        function_list.Children.Add(function_statement());
                        function_list.Children.Add(function_statement_list());
                   }
                }
            return function_list;
        }


        public Node match(Token_Class ExpectedToken)
        {

            if (InputPointer < TokenStream.Count)
            {
                if (ExpectedToken == TokenStream[InputPointer].token_type)
                {
                    InputPointer++;
                    Node newNode = new Node(ExpectedToken.ToString());

                    return newNode;

                }

                else
                {
                    Errors.Error_List.Add("Parsing Error: Expected "
                        + ExpectedToken.ToString() + " and " +
                        TokenStream[InputPointer].token_type.ToString() +
                        "  found\r\n");
                    InputPointer++;
                    return null;
                }
            }
            else
            {
                Errors.Error_List.Add("Parsing Error: Expected "
                        + ExpectedToken.ToString()  + "\r\n");
                InputPointer++;
                return null;
            }
        }

        public static TreeNode PrintParseTree(Node root)
        {
            TreeNode tree = new TreeNode("Parse Tree");
            TreeNode treeRoot = PrintTree(root);
            if (treeRoot != null)
                tree.Nodes.Add(treeRoot);
            return tree;
        }
        static TreeNode PrintTree(Node root)
        {
            if (root == null || root.Name == null)
                return null;
            TreeNode tree = new TreeNode(root.Name);
            if (root.Children.Count == 0)
                return tree;
            foreach (Node child in root.Children)
            {
                if (child == null)
                    continue;
                tree.Nodes.Add(PrintTree(child));
            }
            return tree;
        }
    }
}







        
       
       
       
        