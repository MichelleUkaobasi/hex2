namespace hex2
{
    internal class Program
    {
        static void Main(string[] args)
        {

        }
        static void lengthCheck(string userhex, bool Valid, int Length)

        {

            Valid = false;

            Length = userhex.Length;

            if (Length == 7)

            {



                Valid = true;

            }

            else

            {

                Valid = false;

            }



        }

        static void hashCheck(string firstchar, bool Valid, string userhex)

        {



            firstchar = userhex.Substring(0, 1);

            if (firstchar == "#")

            {



                Valid = true;

            }

            else

            {

                Valid = false;

            }



        }



        static void allCheck(string firstchar, bool Valid, string userhex)

        {



            Valid = true;

            string[] NumOrChar;



            while (Valid == true)

            {

                for (int i = 0; i <= 5; i++)

                {

                    if (10 - Convert.ToInt32(userhex.Substring(i, 1)) <= 10)
                    {

                        NumOrChar[i] = "num";

                    }
                    else if (Convert.ToInt32(userhex.Substring(i, 1)) >= 65 && Convert.ToInt32(userhex.Substring(i, 1)) <= 70)
                    {

                        NumOrChar[i] = "char";



                    }
                    else

                    {

                        Valid = false;

                    }

                }

            }



        }







        static void Function4(string userhex, int r, int g, int b, string NumOrChar)

        {




            return NumOrChar;

            int[] denary;







            for (int i = 0; i <= 5; i++)

            {

                if (NumOrChar[0] = "char")

                {

                    denary[i] = Convert.ToInt32(userhex[i]) - 55;

                }
                else
                {

                    denary[i] = userhex[i];

                }

            }



            r = (denary[0] * 16 ^ 0) + (denary[1] * 16 ^ 1);

            g = (denary[2] * 16 ^ 0) + (denary[3] * 16 ^ 1);

            b = (denary[4] * 16 ^ 0) + (denary[5] * 16 ^ 1);



            Console.WriteLine("The value of Red is " + r);

            Console.WriteLine("The value of Blue is " + b);

            Console.WriteLine("The value of Green is " + g);
        }
    }
}
