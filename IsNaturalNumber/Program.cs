namespace IsNaturalNumber
{
    public class Program
    {
        public static void Main()
        {
            const string MSG_INPUT = "Enter a value to check if it's a natural number: ";
            const string MSG_OK = " is a natural nummber.";
            const string MSG_KO = " is NOT a natural number";

            int value;
            bool isNatural;

            Console.WriteLine(MSG_INPUT);
            isNatural = Int32.TryParse(Console.ReadLine(), out value);

            if (value > 0 && value == value)
            {
                Console.WriteLine($"{value}{MSG_OK}");
            }
			else Console.WriteLine($"{value}{MSG_KO}");
        }
    }
}


/*
 * // PRECONDITION: The algorithm is ready to accept any integer input value.
ALGORITHM IsNaturalNumber
	CONSTANTS
		MSG_INPUT <- "Enter a value to check if it's a natural number:"
		MSG_OK <- " is a natural number."
		MSG_KO <- " is NOT a natural number."
	VARIABLES
		value: INTEGER
		isNatural: BOOLEAN
	BEGIN
		WRITE MSG_INPUT
		READ value

		IF (value >= 0) AND (value == value) THEN
			isNatural <- TRUE
		ELSE
			isNatural <- FALSE
		ENDIF

		IF isNatural THEN
			WRITE value, MSG_OK
		ELSE
			WRITE value, MSG_KO
		ENDIF
END
// POSTCONDITION: The algorithm has read a 'value' and output a message indicating whether 'value' is a 
// natural number.
 */