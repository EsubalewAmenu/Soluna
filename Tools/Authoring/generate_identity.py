"""Rasterize the project's original, geometric sun/moon app and notification icons."""
import math
import struct
import zlib
from pathlib import Path
ROOT=Path(__file__).resolve().parents[2]


def png(path,n,notification=False):
    rows=[]
    for y in range(n):
        row=bytearray()
        for x in range(n):
            u,v=(x+.5)/n,(y+.5)/n
            dx,dy=u-(.50 if notification else .36),v-.5
            r=math.hypot(dx,dy);a=math.atan2(dy,dx)
            sun=r<(.23 if notification else .155) or (r<(.39 if notification else .23) and r>(.28 if notification else .18) and abs(math.sin(a*4))<.24)
            moon=(u-.68)**2+(v-.5)**2<.205**2 and (u-.77)**2+(v-.43)**2>.19**2
            if notification:color=(255,255,255,255 if sun else 0)
            else:color=(246,181,63,255) if sun else (232,229,250,255) if moon else (45,39,72,255)
            row.extend(color)
        rows.append(b'\0'+row)
    def chunk(kind,data):return struct.pack('>I',len(data))+kind+data+struct.pack('>I',zlib.crc32(kind+data)&0xffffffff)
    path.write_bytes(b'\x89PNG\r\n\x1a\n'+chunk(b'IHDR',struct.pack('>IIBBBBB',n,n,8,6,0,0,0))+chunk(b'IDAT',zlib.compress(b''.join(rows),9))+chunk(b'IEND',b''))

if __name__=='__main__':
    png(ROOT/'Assets/Art/SolunaIcon.png',512)
    png(ROOT/'Assets/Art/SolunaAppStoreIcon.png',1024)
    png(ROOT/'Assets/Art/SolunaNotificationSun.png',96,True)
