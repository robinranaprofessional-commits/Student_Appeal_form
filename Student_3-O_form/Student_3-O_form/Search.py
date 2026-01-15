#A program that loads a file reads it and search for a thing

import sys
import base64

def loadFile(file, word):
    counts = {}
    with open(file, 'r') as file:
        for line in file:
            #print(line)
            
            #here, since we used dictionary in c#, we now split the key and values
            parts = line.split('\t',1)      #this ensures that its after 1st tab
            if not parts[0].startswith("Form"):
                continue
            formName = parts[0].split('_')[0]
            #initialize the form count if first time
            if formName not in counts:
                counts[formName] = 0
                
            encoded_string_base64 = parts[1]
            #encoding the base64 strings to bytes
            encoded_bytes = encoded_string_base64.encode('utf-8')
            #decoding base64 bytes into actual bytes
            decoded_bytes = base64.b64decode(encoded_bytes)
            #decoding the original data back into strings
            original = decoded_bytes.decode('utf-8')
            
            count_here = original.lower().count(word.lower())
            
            counts[formName] += count_here
            
        for form in counts:
            print(f"{form}={counts[form]}")
   
    pass

if len(sys.argv) >= 3:
    file=sys.argv[1]                #first argument/variable that is set to take file name 
    word=sys.argv[2]                #Second argument/variable that is set to take word that needs to be searched 
    loadFile(file,word)
else:
    print("No additional arguments were provided.")