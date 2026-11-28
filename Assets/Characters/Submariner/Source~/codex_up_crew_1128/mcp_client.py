import sys, asyncio, json, os, pathlib
from datetime import timedelta
from mcp import ClientSession, StdioServerParameters
from mcp.client.stdio import stdio_client
async def main():
    root=pathlib.Path(__file__).parent
    proc=StdioServerParameters(command=r"C:\Users\Selim\.local\bin\blender-mcp.exe", args=[],env={**os.environ,'BLENDER_MCP_TIMEOUT':'900','BLENDER_MCP_PORT':'9914'})
    async with stdio_client(proc) as (read,write):
        async with ClientSession(read,write,read_timeout_seconds=timedelta(minutes=20)) as s:
            await s.initialize()
            if len(sys.argv)>1:
                scripts=sys.argv[1:]
                src="import bpy, traceback\nenv={'__name__':'__main__'}\n"
                for f in scripts:
                    src+="exec(compile(open("+repr(str(root/f))+", encoding='utf8').read(),"+repr(f)+",'exec'),env)\n"
                src+="result=env.get('report', {'complete':True})"
            else:
                src="import bpy\nresult={'version':bpy.app.version_string,'background':bpy.app.background}"
            r=await s.call_tool('execute_blender_code',{'code':src},read_timeout_seconds=timedelta(minutes=20))
            print(str(r.content)[-7000:])
            if r.isError or any('Traceback (most recent call last)' in getattr(b,'text','') for b in r.content):sys.exit(1)
asyncio.run(main())
