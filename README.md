
# PacketLogger
A simple packet sniffer + decryptor for the game **Xiah**.  
If you're trying to understand how the game talks over the network, this tool gives you everything: raw packets, decrypted payloads, and clean logs.

## What it does
- Logs every packet (incoming + outgoing)
- Decrypts the payload so you can actually read it  
- Shows hex + ASCII  
- Saves logs if you want

![App Screenshot](https://github.com/user-attachments/assets/6d076642-8aad-4857-ae97-51ff48d9174a)

## Requirements
This project uses [sharppcap](https://github.com/dotpcap/sharppcap/tree/master)
