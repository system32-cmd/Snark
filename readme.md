# Snark

Snark is an open-source tool for converting folders into flat binaries and reverting back again, no complex compression needed.
<img width="1920" height="1128" alt="Display" src="https://github.com/user-attachments/assets/130832d1-9398-4a92-88b3-66b5f17cb766" />
### Why would I need to use this?

There are many use cases for tools like Snark, such as easy storage of large and/or numerous folders, or sorting a project build.

### What is the point of this?

The judges are out on this one.

### How do I use this?

To get the standard help list, you run `./snark` (after renaming file), which returns

    snark (DDE2 support)

    Usage:
         snark pack <source_folder> <output_file.bin>
         snark unpack <input_file.bin> <destination_folder>

### How do I compile the source?

To compile from source,
- make sure bflat is in environment variables
- run `git clone https://github.com/system32-cmd/Snark.git`
- verify that the folders are intact
- run `bflat build automate.cs` (or use dotnet run automate.cs)

Alternatively, you can run `dotnet run snark.cs -- <args>` to run on CIL (simpler, but slower and less portable).

