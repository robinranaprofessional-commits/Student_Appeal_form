#A program that loads a file reads it and search for a thing

import sys
import base64

def loadFile(file, word):
    count = 0
    with open(file, 'r') as file:
        for line in file:
            #print(line)
            
            #here, since we used dictionary in c#, we now split the key and values
            parts = line.split('\t',1)      #this ensures that its after 1st tab
            key = parts[0]
            value = parts[1]
            
            encoded_string_base64 = value
            #encoding the base64 strings to bytes
            encoded_bytes = encoded_string_base64.encode('utf-8')
            #decoding base64 bytes into actual bytes
            decoded_bytes = base64.b64decode(encoded_bytes)
            #decoding the original data back into strings
            original = decoded_bytes.decode('utf-8')
            
            if word in original:
                count += 1
    print(count)
    pass

if len(sys.argv) >= 3:
    file=sys.argv[1]                #first argument/variable that is set to take file name 
    word=sys.argv[2]                #Second argument/variable that is set to take word that needs to be searched 
    loadFile(file,word)
else:
    print("No additional arguments were provided.")