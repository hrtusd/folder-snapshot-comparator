# Folder Snapshot Comparator (POC)

A simple, lightweight project built with **Blazor WebAssembly** and a C# **Minimal API**. It lets you scan a local folder path, set a baseline, and see file changes and versions whenever you click a button.

## What it Does
* **On-Demand Scans:** It checks the folder only when you click "Take Snapshot", meaning there are no heavy background services running in the secret.
* **File Versioning:** Every file starts at Version 1. If you modify a file and click the button again, its version goes up by 1.
* **Quick Filter:** A simple toggle switch lets you hide unchanged files so you only see what was added, modified, or deleted.

---

## Known Shortcomings & Limitations
To keep this project short and easy to understand, it has a few limitations you should know about:

1. **Renaming Files Looks Like a Delete + Create**
   * *How it works:* The app looks at files by their names. 
   * *The problem:* If you rename `test.txt` to `notes.txt`, the app doesn't know it's the same file. It will show that `test.txt` was deleted and a brand new `notes.txt` was created at Version 1.

2. **Uses File Dates Instead of Real Content Hashes**
   * *How it works:* The app checks if a file changed by looking at its "Last Modified" date.
   * *The problem:* If a file's content changes but the system date somehow stays the same, the app will miss it. A real-world tool would read the actual file content and make a unique security hash (like SHA-256) to be 100% sure.

3. **No Folder Browser Window**
   * *How it works:* Web browsers block websites from browsing your computer's hard drive for safety reasons (and some browsers like Firefox don't support folder-picking tools at all).
   * *The problem:* Instead of clicking a button to open a window and pick a folder, you have to copy and paste the folder path string manually into the input box.